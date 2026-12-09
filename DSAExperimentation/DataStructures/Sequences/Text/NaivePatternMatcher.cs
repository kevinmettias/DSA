using DSAExperimentation.DataStructures.Capabilities.PatternSets;

namespace DSAExperimentation.DataStructures.Sequences.Text;

// The problem-minimal multi-pattern matcher (program S, rung 7; IMultiPatternMatcher): the patterns kept as given and
// every one compared at every position - no preparation and no index, O(text x total pattern length) at worst, and
// the contract's order falls out of the loops. What wins when the patterns are few and short.
/// <summary>A set of patterns, every one compared at every position of a text.</summary>
public sealed class NaivePatternMatcher : IMultiPatternMatcher
{
    private readonly string[] _patterns;

    /// <inheritdoc/>
    public int PatternCount => _patterns.Length;

    /// <summary>Keeps the patterns, in order.</summary>
    /// <param name="patterns">The patterns, each nonempty.</param>
    public NaivePatternMatcher(IEnumerable<string> patterns)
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

        for (var start = 0; start < text.Length; start++)
        {
            var rest = text[start..];

            for (var patternIndex = 0; patternIndex < _patterns.Length; patternIndex++)
            {
                if (rest.StartsWith(_patterns[patternIndex]))
                {
                    matches.Add(new(start, patternIndex));
                }
            }
        }

        return matches;
    }
}
