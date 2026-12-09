using DSAExperimentation.DataStructures.Capabilities.PatternSets;

namespace DSAExperimentation.DataStructures.Sequences.Text;

// The hashed multi-pattern matcher (program S; the hashing arm of IMultiPatternMatcher): the patterns bucketed by
// length, each bucket's patterns keyed by their rolling hashes, and the text hashed once - so a window of each
// distinct length is one hash and one lookup, verified character by character only when the hash matches.
// O(distinct lengths x text) expected, between the automaton's one pass and one search per pattern.
/// <summary>A set of patterns bucketed by length and found by the rolling hash of each window.</summary>
public sealed class LengthBucketMatcher : IMultiPatternMatcher
{
    private readonly string[] _patterns;
    private readonly (int Length, Dictionary<RollingHashValue, List<int>> ByHash)[] _buckets;

    /// <inheritdoc/>
    public int PatternCount => _patterns.Length;

    /// <summary>Buckets the patterns by length and hashes each.</summary>
    /// <param name="patterns">The patterns, each nonempty.</param>
    public LengthBucketMatcher(IEnumerable<string> patterns)
    {
        ArgumentNullException.ThrowIfNull(patterns);
        _patterns = [.. patterns];
        _buckets = [.. Enumerable.Range(0, _patterns.Length).GroupBy(index => _patterns[index].Length).Select(group => (group.Key, BucketOf(group)))];
    }

    // A bucket's patterns keyed by hash, patterns that share a hash kept together.
    private Dictionary<RollingHashValue, List<int>> BucketOf(IEnumerable<int> patternIndexes)
    {
        var byHash = new Dictionary<RollingHashValue, List<int>>();

        foreach (var patternIndex in patternIndexes)
        {
            var pattern = _patterns[patternIndex];
            var hash = new RollingHash(pattern).Hash(0, pattern.Length);

            if (!byHash.TryGetValue(hash, out var indexes))
            {
                indexes = [];
                byHash[hash] = indexes;
            }

            indexes.Add(patternIndex);
        }

        return byHash;
    }

    /// <inheritdoc/>
    public int PatternLength(int patternIndex) => _patterns[patternIndex].Length;

    /// <inheritdoc/>
    public List<PatternMatch> FindAll(ReadOnlySpan<char> text)
    {
        var matches = new List<PatternMatch>();
        var windows = new RollingHash(text);

        foreach (var (length, byHash) in _buckets)
        {
            for (var start = 0; start + length <= text.Length; start++)
            {
                if (byHash.TryGetValue(windows.Hash(start, length), out var indexes))
                {
                    AddVerified(text.Slice(start, length), start, indexes, matches);
                }
            }
        }

        matches.Sort(PatternMatch.CompareByStartThenPattern);

        return matches;
    }

    // The candidates whose characters the window really holds; a hash collision is dropped here.
    private void AddVerified(ReadOnlySpan<char> window, int start, List<int> candidates, List<PatternMatch> matches)
    {
        foreach (var patternIndex in candidates)
        {
            if (window.SequenceEqual(_patterns[patternIndex]))
            {
                matches.Add(new(start, patternIndex));
            }
        }
    }
}
