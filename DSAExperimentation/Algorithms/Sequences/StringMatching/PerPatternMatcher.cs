using DSAExperimentation.DataStructures.Capabilities.PatternSets;

namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// The general multi-pattern matcher (program S; the injected arm of IMultiPatternMatcher): each pattern searched on
// its own by any single-pattern search, its type a type argument - the prefix function, the Z-function or the rolling
// hash - and the occurrences merged into the contract's order. O(patterns x text) where the automaton reads the text
// once, the price of reusing one-pattern searches instead of building a structure for the set. It lives beside the
// searches it composes, an algorithm tier type stating a data-structure contract as ReachabilityPartition does.
/// <summary>A set of patterns, each searched on its own by a single-pattern search.</summary>
/// <typeparam name="TSearch">The single-pattern search.</typeparam>
public sealed class PerPatternMatcher<TSearch> : IMultiPatternMatcher
    where TSearch : struct, IPatternSearch
{
    private readonly string[] _patterns;

    /// <inheritdoc/>
    public int PatternCount => _patterns.Length;

    /// <summary>Keeps the patterns, in order.</summary>
    /// <param name="patterns">The patterns, each nonempty.</param>
    public PerPatternMatcher(IEnumerable<string> patterns)
    {
        ArgumentNullException.ThrowIfNull(patterns);
        _patterns = [.. patterns];
    }

    /// <inheritdoc/>
    public int PatternLength(int patternIndex) => _patterns[patternIndex].Length;

    /// <inheritdoc/>
    public List<PatternMatch> FindAll(ReadOnlySpan<char> text)
    {
        var matches = new List<PatternMatch>();

        for (var patternIndex = 0; patternIndex < _patterns.Length; patternIndex++)
        {
            foreach (var start in TSearch.FindAll(text, _patterns[patternIndex]))
            {
                matches.Add(new(start, patternIndex));
            }
        }

        matches.Sort(PatternMatch.CompareByStartThenPattern);

        return matches;
    }
}
