using DSAExperimentation.Products.Sequences.Substrings;
using DSAExperimentation.Values;

namespace DSAExperimentation.Products.Sequences.Text;

// The hashed substring index (program S; the hashing arm of the substring-index contracts): no suffix structure at
// all, only the text's rolling prefix hashes - a pattern found by hashing it once and sliding its window over the text,
// O(n) a query with each hash match checked character by character, and the longest repeat by binary search over its
// length, each length's windows hashed into a dictionary, O(n log n). Its build is one pass, where the suffix array,
// tree and automaton spend O(n log n) or O(n) building a structure that answers a query in O(m log n) or O(m); it wins
// when the queries are few and loses when they are many.
/// <summary>A text indexed by its rolling prefix hashes alone, every query a slide over the text.</summary>
public sealed class HashedTextIndex : ICountingSubstringIndex, ILocatingSubstringIndex, ILongestRepeatIndex
{
    private const int NotFound = -1;

    private readonly string _text;
    private readonly RollingHash _windows;

    /// <summary>Hashes every prefix of the text.</summary>
    /// <param name="text">The text.</param>
    public HashedTextIndex(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        _text = text;
        _windows = new RollingHash(text);
    }

    /// <inheritdoc/>
    public bool HasSubstring(ReadOnlySpan<char> pattern) => pattern.IsEmpty || NextStartOf(pattern, HashOf(pattern), 0) >= 0;

    /// <inheritdoc/>
    public int CountOccurrences(ReadOnlySpan<char> pattern) => StartsOf(pattern).Count;

    /// <inheritdoc/>
    public IEnumerable<int> FindOccurrences(ReadOnlySpan<char> pattern) => StartsOf(pattern);

    /// <inheritdoc/>
    public SubstringOccurrence FindLongestRepeat()
    {
        var (shortest, longest, best) = (1, _text.Length - 1, SubstringOccurrence.Empty);

        while (shortest <= longest)
        {
            var length = shortest + ((longest - shortest) / AlgorithmConstants.HalvingFactor);

            if (TryRepeatOfLength(length, out var start))
            {
                best = new(start, length);
                shortest = length + 1;
            }
            else
            {
                longest = length - 1;
            }
        }

        return best;
    }

    // A substring of this length the text holds twice, found by each window's hash; a repeat of one length implies
    // one of every shorter length, which is what lets the length be searched.
    private bool TryRepeatOfLength(int length, out int start)
    {
        var firstAt = new Dictionary<RollingHashValue, int>();

        for (var candidate = 0; candidate + length <= _text.Length; candidate++)
        {
            var hash = _windows.Hash(candidate, length);

            if (firstAt.TryGetValue(hash, out var earlier) && IsSameWindow(earlier, candidate, length))
            {
                start = earlier;

                return true;
            }

            firstAt.TryAdd(hash, candidate);
        }

        start = 0;

        return false;
    }

    // Whether two windows of the text hold the same characters - a hash match confirmed.
    private bool IsSameWindow(int first, int second, int length)
    {
        var firstWindow = _text.AsSpan(first, length);
        var secondWindow = _text.AsSpan(second, length);

        return firstWindow.SequenceEqual(secondWindow);
    }

    // Every start at which the pattern occurs; the empty pattern occurs at every position.
    private List<int> StartsOf(ReadOnlySpan<char> pattern)
    {
        if (pattern.IsEmpty)
        {
            return [.. Enumerable.Range(0, _text.Length + 1)];
        }

        var (starts, target) = (new List<int>(), HashOf(pattern));

        for (var start = NextStartOf(pattern, target, 0); start >= 0; start = NextStartOf(pattern, target, start + 1))
        {
            starts.Add(start);
        }

        return starts;
    }

    private static RollingHashValue HashOf(ReadOnlySpan<char> pattern) => new RollingHash(pattern).Hash(0, pattern.Length);

    // The first start at or after the given one at which a nonempty pattern occurs, or -1: each window's hash is
    // compared with the pattern's, and a match checked character by character.
    private int NextStartOf(ReadOnlySpan<char> pattern, RollingHashValue target, int from)
    {
        for (var start = from; start + pattern.Length <= _text.Length; start++)
        {
            if (_windows.Hash(start, pattern.Length) == target && IsHeldAt(start, pattern))
            {
                return start;
            }
        }

        return NotFound;
    }

    // Whether the text holds the pattern's characters at a start.
    private bool IsHeldAt(int start, ReadOnlySpan<char> pattern)
    {
        var window = _text.AsSpan(start, pattern.Length);

        return window.SequenceEqual(pattern);
    }
}
