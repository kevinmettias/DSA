using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The general range-add, range-sum structure (program S; the injected arm of IRangeAddRangeQuery): the two
// difference sequences kept in any point-add range query, its type a type argument and its construction a
// function - a range add is two point adds to each, and a prefix sum to i is (i + 1) times the first's prefix less
// the second's. Any IPointAddRangeQuery the library has - the Fenwick tree under addition, the dedicated sum
// Fenwick tree - becomes a range-update structure without a range-update implementation of its own.
// SumRangeFenwickTree is the same scheme with both trees written inline.
/// <summary>Range additions and range sums kept as two difference sequences in any point-add range query.</summary>
/// <typeparam name="Element">An integer type: a range is a difference of prefixes, which needs exact sums.</typeparam>
/// <typeparam name="TTree">The point-add range query each difference sequence is kept in.</typeparam>
public sealed class DifferenceTrees<Element, TTree> : IRangeAddRangeQuery<Element>
    where Element : IBinaryInteger<Element>
    where TTree : IPointAddRangeQuery<Element>
{
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the difference trees, or left exceeded right.";

    private readonly TTree _differences;
    private readonly TTree _weighted;

    /// <inheritdoc/>
    public int Count => _differences.Count;

    /// <summary>Builds both difference sequences over a sequence of zeros.</summary>
    /// <param name="count">The sequence's length.</param>
    /// <param name="buildTree">Builds a point-add range query of zeros over a length.</param>
    public DifferenceTrees(int count, Func<int, TTree> buildTree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentNullException.ThrowIfNull(buildTree);
        _differences = buildTree(count);
        _weighted = buildTree(count);
    }

    /// <inheritdoc/>
    public void RangeAdd(int left, int right, Element delta)
    {
        RangeBounds.ValidateRange(left, right, Count, RangeOutOfBoundsMessage);
        AddDifference(left, delta);

        if (right + 1 < Count)
        {
            AddDifference(right + 1, -delta);
        }
    }

    // A difference at one position, and the same difference weighted by that position.
    private void AddDifference(int index, Element delta)
    {
        var weightedDelta = delta * Element.CreateTruncating(index);
        _differences.Add(index, delta);
        _weighted.Add(index, weightedDelta);
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, Count, RangeOutOfBoundsMessage);

        return PrefixSum(right + 1) - PrefixSum(left);
    }

    // The sum of the first `length` elements: length times the differences' prefix, less the weighted prefix.
    private Element PrefixSum(int length)
    {
        if (length == 0)
        {
            return Element.Zero;
        }

        var differences = _differences.Query(0, length - 1);
        var weighted = _weighted.Query(0, length - 1);

        return (differences * Element.CreateTruncating(length)) - weighted;
    }
}
