namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// ZFunction's search as an IPatternSearch witness (program S): the Z-function.
/// <summary>ZFunction's search as a single-pattern search strategy.</summary>
public readonly struct ZFunctionPatternSearch : IPatternSearch
{
    /// <inheritdoc/>
    public static List<int> FindAll(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern) => ZFunction.FindAll(text, pattern);
}
