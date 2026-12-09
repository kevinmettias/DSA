using DSAExperimentation.Algorithms.Sequences.StringMatching;
using DSAExperimentation.DataStructures.Graphs.Automata;
using DSAExperimentation.DataStructures.Sequences.Text;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PatternSets;

// The multi-pattern matchers' configurations, each running MultiPatternMatcherContractTests (program S): the
// Aho-Corasick automaton; one search per pattern under the prefix function, the Z-function and the rolling hash; the
// length buckets; and the naive comparison.
public static partial class MultiPatternMatcherContracts
{
    /// <summary>The Aho-Corasick automaton.</summary>
    public sealed class Automaton : MultiPatternMatcherContractTests<AhoCorasick>
    {
        protected override AhoCorasick Create(IEnumerable<string> patterns) => new(patterns);
    }

    /// <summary>One prefix-function search per pattern.</summary>
    public sealed class PerPatternPrefixFunction : MultiPatternMatcherContractTests<PerPatternMatcher<PrefixFunctionPatternSearch>>
    {
        protected override PerPatternMatcher<PrefixFunctionPatternSearch> Create(IEnumerable<string> patterns) => new(patterns);
    }

    /// <summary>One Z-function search per pattern.</summary>
    public sealed class PerPatternZFunction : MultiPatternMatcherContractTests<PerPatternMatcher<ZFunctionPatternSearch>>
    {
        protected override PerPatternMatcher<ZFunctionPatternSearch> Create(IEnumerable<string> patterns) => new(patterns);
    }

    /// <summary>One rolling-hash search per pattern.</summary>
    public sealed class PerPatternRollingHash : MultiPatternMatcherContractTests<PerPatternMatcher<RollingHashPatternSearch>>
    {
        protected override PerPatternMatcher<RollingHashPatternSearch> Create(IEnumerable<string> patterns) => new(patterns);
    }

    /// <summary>The patterns bucketed by length under the rolling hash.</summary>
    public sealed class LengthBuckets : MultiPatternMatcherContractTests<LengthBucketMatcher>
    {
        protected override LengthBucketMatcher Create(IEnumerable<string> patterns) => new(patterns);
    }

    /// <summary>Every pattern compared at every position.</summary>
    public sealed class Naive : MultiPatternMatcherContractTests<NaivePatternMatcher>
    {
        protected override NaivePatternMatcher Create(IEnumerable<string> patterns) => new(patterns);
    }
}
