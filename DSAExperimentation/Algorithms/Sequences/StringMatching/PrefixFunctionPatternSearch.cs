namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// PrefixFunctionSearch's search as an IPatternSearch witness (program S): the prefix function (Knuth-Morris-Pratt).
/// <summary>PrefixFunctionSearch's search as a single-pattern search strategy.</summary>
public readonly struct PrefixFunctionPatternSearch : IPatternSearch
{
    /// <inheritdoc/>
    public static List<int> FindAll(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern) => PrefixFunctionSearch.FindAll(text, pattern);
}
