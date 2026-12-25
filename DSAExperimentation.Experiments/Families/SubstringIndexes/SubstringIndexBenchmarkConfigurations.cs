using DSAExperimentation.Experiments.Declarations;
using HashedTextIndex = DSAExperimentation.DataStructures.Sequences.Text.HashedTextIndex;
using SuffixArrayIndex = DSAExperimentation.DataStructures.Sequences.Text.SuffixArrayIndex;
using SuffixAutomatonStructure = DSAExperimentation.Relations.Graphs.Automata.SuffixAutomaton;
using SuffixTreeStructure = DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries.SuffixTree;

namespace DSAExperimentation.Experiments.Families.SubstringIndexes;

// The substring-index benchmark strategies (program S; phase 5): the sorted suffix array, the compressed suffix tree,
// the suffix automaton and the hashed text, each a prepared strategy the benchmark's four query modes dispatch to
// through its concrete type. The structures' law coverage lives in SubstringIndexConfigurations; this family declares
// the benchmark strategies alone.
/// <summary>The substring-index benchmark family's configurations and their query strategies.</summary>
[Family(typeof(SubstringIndexBenchmarkConfigurations.ISubstringIndexStrategy<>), Benchmark = "SubstringIndexBenchmarks")]
public static class SubstringIndexBenchmarkConfigurations
{
    private const string NoLawSuite = "the substring-index structures' law coverage lives in SubstringIndexConfigurations; this family declares the benchmark strategies";

    /// <summary>A substring-index query strategy holding its built index.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface ISubstringIndexStrategy<TSelf>
        where TSelf : struct, ISubstringIndexStrategy<TSelf>
    {
        /// <summary>Counts the patterns the index holds as substrings.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="patterns">The patterns to look up.</param>
        /// <returns>The number of present patterns.</returns>
        static abstract long CountPresent(TSelf strategy, string[] patterns);

        /// <summary>Sums the occurrences of every pattern.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="patterns">The patterns to count.</param>
        /// <returns>The total number of occurrences.</returns>
        static abstract long SumOccurrences(TSelf strategy, string[] patterns);

        /// <summary>Finds the longest repeated substring's length.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <returns>The longest repeat's length.</returns>
        static abstract long LongestRepeat(TSelf strategy);

        /// <summary>Builds a fresh index over the text and asks it for the empty pattern's occurrences.</summary>
        /// <param name="text">The text to index.</param>
        /// <returns>The occurrence count of the empty pattern after building.</returns>
        static abstract long Build(string text);
    }

    /// <summary>The sorted suffix array, the baseline.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The strategy holding the index.</returns>
    [Configuration("SortedSuffixArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static SortedSuffixArrayStrategy SortedSuffixArray(string text) => new(new SuffixArrayIndex(text));

    /// <summary>The compressed suffix tree.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The strategy holding the index.</returns>
    [Configuration("CompressedSuffixTree", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static CompressedSuffixTreeStrategy CompressedSuffixTree(string text) => new(new SuffixTreeStructure(text));

    /// <summary>The suffix automaton.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The strategy holding the index.</returns>
    [Configuration("MinimalSuffixAutomaton", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static MinimalSuffixAutomatonStrategy MinimalSuffixAutomaton(string text) => new(new SuffixAutomatonStructure(text));

    /// <summary>The hashed text index.</summary>
    /// <param name="text">The text to index.</param>
    /// <returns>The strategy holding the index.</returns>
    [Configuration("HashedText", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static HashedTextStrategy HashedText(string text) => new(new HashedTextIndex(text));

    /// <summary>The sorted suffix array strategy.</summary>
    public readonly struct SortedSuffixArrayStrategy : ISubstringIndexStrategy<SortedSuffixArrayStrategy>
    {
        private readonly SuffixArrayIndex _index;

        /// <summary>Creates the strategy over an index.</summary>
        /// <param name="index">The built suffix array index.</param>
        public SortedSuffixArrayStrategy(SuffixArrayIndex index) => _index = index;

        /// <inheritdoc/>
        public static long CountPresent(SortedSuffixArrayStrategy strategy, string[] patterns)
        {
            long present = 0;

            foreach (var pattern in patterns)
            {
                if (strategy._index.HasSubstring(pattern))
                {
                    present++;
                }
            }

            return present;
        }

        /// <inheritdoc/>
        public static long SumOccurrences(SortedSuffixArrayStrategy strategy, string[] patterns)
        {
            long occurrences = 0;

            foreach (var pattern in patterns)
            {
                occurrences += strategy._index.CountOccurrences(pattern);
            }

            return occurrences;
        }

        /// <inheritdoc/>
        public static long LongestRepeat(SortedSuffixArrayStrategy strategy) =>
            strategy._index.SuffixArray.FindLongestRepeat().Length;

        /// <inheritdoc/>
        public static long Build(string text) => new SuffixArrayIndex(text).CountOccurrences(string.Empty);
    }

    /// <summary>The compressed suffix tree strategy.</summary>
    public readonly struct CompressedSuffixTreeStrategy : ISubstringIndexStrategy<CompressedSuffixTreeStrategy>
    {
        private readonly SuffixTreeStructure _index;

        /// <summary>Creates the strategy over an index.</summary>
        /// <param name="index">The built suffix tree.</param>
        public CompressedSuffixTreeStrategy(SuffixTreeStructure index) => _index = index;

        /// <inheritdoc/>
        public static long CountPresent(CompressedSuffixTreeStrategy strategy, string[] patterns)
        {
            long present = 0;

            foreach (var pattern in patterns)
            {
                if (strategy._index.HasSubstring(pattern))
                {
                    present++;
                }
            }

            return present;
        }

        /// <inheritdoc/>
        public static long SumOccurrences(CompressedSuffixTreeStrategy strategy, string[] patterns)
        {
            long occurrences = 0;

            foreach (var pattern in patterns)
            {
                occurrences += strategy._index.CountOccurrences(pattern);
            }

            return occurrences;
        }

        /// <inheritdoc/>
        public static long LongestRepeat(CompressedSuffixTreeStrategy strategy) =>
            strategy._index.FindLongestRepeat().Length;

        /// <inheritdoc/>
        public static long Build(string text) => new SuffixTreeStructure(text).CountOccurrences(string.Empty);
    }

    /// <summary>The suffix automaton strategy.</summary>
    public readonly struct MinimalSuffixAutomatonStrategy : ISubstringIndexStrategy<MinimalSuffixAutomatonStrategy>
    {
        private readonly SuffixAutomatonStructure _index;

        /// <summary>Creates the strategy over an index.</summary>
        /// <param name="index">The built suffix automaton.</param>
        public MinimalSuffixAutomatonStrategy(SuffixAutomatonStructure index) => _index = index;

        /// <inheritdoc/>
        public static long CountPresent(MinimalSuffixAutomatonStrategy strategy, string[] patterns)
        {
            long present = 0;

            foreach (var pattern in patterns)
            {
                if (strategy._index.HasSubstring(pattern))
                {
                    present++;
                }
            }

            return present;
        }

        /// <inheritdoc/>
        public static long SumOccurrences(MinimalSuffixAutomatonStrategy strategy, string[] patterns)
        {
            long occurrences = 0;

            foreach (var pattern in patterns)
            {
                occurrences += strategy._index.CountOccurrences(pattern);
            }

            return occurrences;
        }

        /// <inheritdoc/>
        public static long LongestRepeat(MinimalSuffixAutomatonStrategy strategy) =>
            strategy._index.FindLongestRepeat().Length;

        /// <inheritdoc/>
        public static long Build(string text) => new SuffixAutomatonStructure(text).CountOccurrences(string.Empty);
    }

    /// <summary>The hashed text strategy.</summary>
    public readonly struct HashedTextStrategy : ISubstringIndexStrategy<HashedTextStrategy>
    {
        private readonly HashedTextIndex _index;

        /// <summary>Creates the strategy over an index.</summary>
        /// <param name="index">The built hashed text index.</param>
        public HashedTextStrategy(HashedTextIndex index) => _index = index;

        /// <inheritdoc/>
        public static long CountPresent(HashedTextStrategy strategy, string[] patterns)
        {
            long present = 0;

            foreach (var pattern in patterns)
            {
                if (strategy._index.HasSubstring(pattern))
                {
                    present++;
                }
            }

            return present;
        }

        /// <inheritdoc/>
        public static long SumOccurrences(HashedTextStrategy strategy, string[] patterns)
        {
            long occurrences = 0;

            foreach (var pattern in patterns)
            {
                occurrences += strategy._index.CountOccurrences(pattern);
            }

            return occurrences;
        }

        /// <inheritdoc/>
        public static long LongestRepeat(HashedTextStrategy strategy) =>
            strategy._index.FindLongestRepeat().Length;

        /// <inheritdoc/>
        public static long Build(string text) => new HashedTextIndex(text).CountOccurrences(string.Empty);
    }
}
