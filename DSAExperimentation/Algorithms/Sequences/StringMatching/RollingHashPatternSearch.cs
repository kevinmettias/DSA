namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// RollingHashSearch's search as an IPatternSearch witness (program S): the rolling hash (Rabin-Karp), its candidates verified.
/// <summary>RollingHashSearch's search as a single-pattern search strategy.</summary>
public readonly struct RollingHashPatternSearch : IPatternSearch
{
    /// <inheritdoc/>
    public static List<int> FindAll(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern) => RollingHashSearch.FindAll(text, pattern);
}
