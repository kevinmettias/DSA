using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;
using DSAExperimentation.Relations.Graphs.Automata;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The labeled transition tree experiment (ARCHITECTURE 21.10): one set of paths and probes walked over the general
// labeled transition tree of dense state indices against the same paths held by the dense-slot word trie. Both
// arms build from the paths and walk the probes through the shared ILabeledTransitionLookup and LabeledWalk; the
// row is the general transition tree's map lookup against the trie's child store.
/// <summary>The labeled transition tree family's configurations and their walk strategies.</summary>
[Family(typeof(LabeledTransitionTreeConfigurations.ILabeledTransitionTreeStrategy<>), Benchmark = "LabeledTransitionTreeBenchmarks")]
public static class LabeledTransitionTreeConfigurations
{
    private const string NoLawSuite = "the labeled transition tree experiment has no generic law suite; its harness tests hold the arms to one answer";

    /// <summary>A labeled transition walk strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface ILabeledTransitionTreeStrategy<TSelf>
        where TSelf : struct, ILabeledTransitionTreeStrategy<TSelf>
    {
        /// <summary>Builds from the paths and walks each probe from the root.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="paths">The paths inserted into the transition tree.</param>
        /// <param name="probes">The probes to walk.</param>
        /// <returns>Whether each probe leads somewhere, in probe order.</returns>
        static abstract bool[] Walk(TSelf strategy, string[] paths, string[] probes);
    }

    /// <summary>The general labeled transition tree over dense state indices, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("GeneralTransitionTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static GeneralTransitionTreeStrategy GeneralTransitionTree() => default;

    /// <summary>The dense-slot word trie.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("PrefixTrie", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static PrefixTrieStrategy PrefixTrie() => default;

    /// <summary>The general labeled transition tree strategy.</summary>
    public readonly struct GeneralTransitionTreeStrategy : ILabeledTransitionTreeStrategy<GeneralTransitionTreeStrategy>
    {
        /// <inheritdoc/>
        public static bool[] Walk(GeneralTransitionTreeStrategy strategy, string[] paths, string[] probes)
        {
            var tree = new LabeledTransitionTree<char>();

            foreach (var path in paths)
            {
                var state = LabeledTransitionTree<char>.Root;

                foreach (var label in path)
                {
                    state = tree.GetOrAddTargetFrom(state, label);
                }
            }

            var answers = new bool[probes.Length];
            var lookup = new TreeLookup(tree);

            for (var probe = 0; probe < probes.Length; probe++)
            {
                answers[probe] = LabeledWalk.TryWalk(lookup, LabeledTransitionTree<char>.Root, probes[probe].AsSpan(), out _);
            }

            return answers;
        }

        private readonly struct TreeLookup(LabeledTransitionTree<char> tree) : ILabeledTransitionLookup<int, char>
        {
            public bool TryTargetFrom(int state, char label, out int target) => tree.TryTargetFrom(state, label, out target);
        }
    }

    /// <summary>The dense-slot word trie strategy.</summary>
    public readonly struct PrefixTrieStrategy : ILabeledTransitionTreeStrategy<PrefixTrieStrategy>
    {
        /// <inheritdoc/>
        public static bool[] Walk(PrefixTrieStrategy strategy, string[] paths, string[] probes)
        {
            var trie = new Trie<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>();

            foreach (var path in paths)
            {
                trie.Set(path, 1);
            }

            var lookup = new TrieTransitionLookup<AlphabetSlots<EnglishLowercase, DenseTrieLayout, int>, int>();
            var answers = new bool[probes.Length];

            for (var probe = 0; probe < probes.Length; probe++)
            {
                var state = trie.Root;
                var walked = true;

                foreach (var label in probes[probe])
                {
                    if (!lookup.TryTargetFrom(state, label, out state))
                    {
                        walked = false;
                        break;
                    }
                }

                answers[probe] = walked;
            }

            return answers;
        }
    }
}
