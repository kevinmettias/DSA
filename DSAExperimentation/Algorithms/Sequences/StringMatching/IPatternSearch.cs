namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// One pattern's search as a strategy (program S): the starts at which one pattern occurs in a text, the question
// PrefixFunctionSearch, ZFunction and RollingHashSearch each answer, named so that PerPatternMatcher can take any of
// them as a type argument. A struct witness per search keeps the call direct.
/// <summary>A single-pattern search, as a static strategy.</summary>
public interface IPatternSearch
{
    /// <summary>Every start at which a pattern occurs in a text, in increasing order.</summary>
    /// <param name="text">The text.</param>
    /// <param name="pattern">The pattern.</param>
    /// <returns>The starts.</returns>
    static abstract List<int> FindAll(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern);
}
