using DSAExperimentation.DataStructures.Capabilities.PatternSets;

namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// The consumer the multi-pattern contract is written for (program S): a text's index pairs (LC 1065), every
// [start, end] at which some pattern occurs, in order and each once - written once against IMultiPatternMatcher and
// run unchanged over the automaton, one search per pattern under any search, the length buckets and the naive
// comparison.
/// <summary>Readings of a text that rely on the multi-pattern contract alone.</summary>
public static class PatternSetReadings
{
    /// <summary>Every inclusive [start, end] at which a pattern occurs, by start and then by end, each once.</summary>
    /// <typeparam name="TMatcher">The multi-pattern matcher.</typeparam>
    /// <param name="matcher">The patterns, prepared.</param>
    /// <param name="text">The text.</param>
    /// <returns>The index pairs.</returns>
    public static (int Start, int End)[] IndexPairsOf<TMatcher>(TMatcher matcher, string text)
        where TMatcher : IMultiPatternMatcher
    {
        ArgumentNullException.ThrowIfNull(text);

        return [.. matcher.FindAll(text).Select(match => (match.Start, match.Start + matcher.PatternLength(match.PatternIndex) - 1)).Distinct().Order()];
    }
}
