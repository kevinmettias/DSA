namespace DSAExperimentation.DataStructures.Capabilities.PatternSets;

// One occurrence of a pattern (program S), the multi-pattern contract's answer: what AhoCorasickMatch was before the
// contract had other implementations, with the order every implementation reports in.
/// <summary>One occurrence of a pattern in a text.</summary>
/// <param name="Start">The index in the text at which the pattern begins.</param>
/// <param name="PatternIndex">The pattern's place in the order the patterns were given.</param>
public readonly record struct PatternMatch(int Start, int PatternIndex)
{
    /// <summary>The contract's order: by start, then by pattern index.</summary>
    /// <param name="first">One occurrence.</param>
    /// <param name="second">The other occurrence.</param>
    /// <returns>Negative, zero or positive as the first comes before, with or after the second.</returns>
    public static int CompareByStartThenPattern(PatternMatch first, PatternMatch second)
    {
        if (first.Start != second.Start)
        {
            return first.Start.CompareTo(second.Start);
        }

        return first.PatternIndex.CompareTo(second.PatternIndex);
    }
}
