using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.DataStructures.Sequences.Text;

// The longest common prefix of any two suffixes, read off a SuffixArray: O(n) to prepare, then
// O(log n) per query. Two suffixes share exactly the shortest of the neighbour prefixes sorted
// between them, so one range minimum over the array's LongestCommonPrefixArray answers a query -
// this repo's SegmentTree<int, Minimum<int>>, as PreOrderLowestCommonAncestor reads its ancestors.
//
// A composition beside the array rather than a part of it, so a caller that never asks pays
// nothing: the range minimum is built here, never by SuffixArray's constructor. Since program S it
// states ICommonPrefixQueries beside a rolling hash searched by length and a direct comparison, and
// the range minimum is a type argument: a segment tree - O(n) preparation and memory, O(log n) a
// query - or a sparse table - O(n log n) preparation, O(1) a query, the caller with many more
// queries than characters. A suffix tree answers the query as the depth of two leaves' lowest
// common ancestor, the same range minimum over its leaves in order; a suffix automaton's link tree
// answers the mirror question, the longest common suffix of two prefixes, not this one.
/// <summary>
/// Answers the longest common prefix of any two suffixes of a text by one range minimum over a suffix
/// array's neighbour prefixes - O(log n) a query over a segment tree, O(1) over a sparse table.
/// </summary>
/// <typeparam name="TRangeMinimum">The range-minimum structure over the neighbour prefixes.</typeparam>
public sealed class LongestCommonPrefixQueries<TRangeMinimum> : ICommonPrefixQueries
    where TRangeMinimum : IRangeQuery<int>
{
    private readonly SuffixArray _suffixArray;
    private readonly TRangeMinimum _neighbourPrefixes;

    /// <inheritdoc/>
    public int Length => _suffixArray.Rank.Length;

    /// <summary>Builds the range minimum over a suffix array's neighbour prefixes.</summary>
    /// <param name="suffixArray">The suffix array of the text.</param>
    /// <param name="buildMinimum">Builds the range-minimum structure over the neighbour prefixes it is given.</param>
    public LongestCommonPrefixQueries(SuffixArray suffixArray, Func<IReadOnlyList<int>, TRangeMinimum> buildMinimum)
    {
        ArgumentNullException.ThrowIfNull(suffixArray);
        ArgumentNullException.ThrowIfNull(buildMinimum);
        _suffixArray = suffixArray;
        _neighbourPrefixes = buildMinimum(suffixArray.LongestCommonPrefixArray);
    }

    /// <summary>Measures how long a prefix two suffixes of the text share.</summary>
    /// <param name="firstSuffix">The position in the text where one suffix starts.</param>
    /// <param name="secondSuffix">
    /// The position where the other starts, which may be the first's own.
    /// </param>
    /// <returns>
    /// The length of their longest common prefix, as the array's comparer compares characters; a
    /// suffix shares all of itself with itself.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A position is outside [0, text length).
    /// </exception>
    public int LongestCommonPrefix(int firstSuffix, int secondSuffix)
    {
        var rank = _suffixArray.Rank;
        RangeBounds.ValidateIndex(firstSuffix, rank.Length, CommonPrefixConstants.PositionMessage);
        RangeBounds.ValidateIndex(secondSuffix, rank.Length, CommonPrefixConstants.PositionMessage);

        if (firstSuffix == secondSuffix)
        {
            return rank.Length - firstSuffix;
        }

        return ShortestNeighbourPrefixBetween(rank[firstSuffix], rank[secondSuffix]);
    }

    // The neighbour prefixes between two ranks are those of the pairs from the earlier rank up to
    // the pair that ends at the later one.
    private int ShortestNeighbourPrefixBetween(int firstRank, int secondRank)
    {
        var earlier = Math.Min(firstRank, secondRank);
        var later = Math.Max(firstRank, secondRank);
        return _neighbourPrefixes.Query(earlier, later - 1);
    }
}
