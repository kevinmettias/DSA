using System.Numerics;
using DSAExperimentation.Operations.Aggregation;
using DSAExperimentation.Products.Sequences;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

// The dedicated range-add, range-sum Fenwick tree (program S; the dedicated arm of IRangeAddRangeQuery): the two
// difference arrays written by hand - one of the differences, one of the differences weighted by position - so a
// prefix sum to i is (i + 1) times the first's prefix less the second's, with plain addition over any INumber and
// the low-bit loops inline.
//
// Its specialization record: replaces RangeFenwickTree<Element, TOperation> configured for addition under
// IRangeAddRangeQuery; binds the algebra to addition and eliminates the product group's pairs, so the two arrays
// are separate and each step updates a number rather than a tuple through two witnesses; keeps the decomposition
// (the same two implicit Fenwick trees over the differences); resource change: none in storage (two arrays of
// n + 1 where the general tree keeps one of pairs); proof obligation: the contract suite both run.
/// <summary>Range additions and range sums in two hand-written Fenwick trees over the differences.</summary>
/// <typeparam name="Element">An integer type: a range is a difference of prefixes, which needs exact sums.</typeparam>
public sealed class SumRangeFenwickTree<Element> : IRangeAddRangeQuery<Element>
    where Element : IBinaryInteger<Element>
{
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the sum range Fenwick tree, or left exceeded right.";

    // One-based, slot 0 unused: the differences, and the differences weighted by their positions.
    private readonly Element[] _differences;
    private readonly Element[] _weighted;

    /// <inheritdoc/>
    public int Count { get; }

    /// <summary>Builds a tree over a sequence of zeros.</summary>
    /// <param name="count">The sequence's length.</param>
    public SumRangeFenwickTree(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        Count = count;
        _differences = new Element[count + 1];
        _weighted = new Element[count + 1];
        Array.Fill(_differences, Element.Zero);
        Array.Fill(_weighted, Element.Zero);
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

        for (var slot = index + 1; slot <= Count; slot += slot & -slot)
        {
            _differences[slot] += delta;
            _weighted[slot] += weightedDelta;
        }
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
        var (differences, weighted) = (Element.Zero, Element.Zero);

        for (var slot = length; slot > 0; slot -= slot & -slot)
        {
            differences += _differences[slot];
            weighted += _weighted[slot];
        }

        return (differences * Element.CreateTruncating(length)) - weighted;
    }
}
