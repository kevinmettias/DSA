using System.Numerics;
using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The lazy segment tree configured for range additions and range sums (program S; the general-engine arm of
// IRangeAddRangeQuery): SegmentTree's lazy-propagation configuration under RangeAddSumOperation, which already
// answers the workload under its own names. A class cannot implement IRangeAddRangeQuery only when its update
// operation adds, so this configuration declares it and forwards; it also absorbs a zero delta, which the tree
// reserves to mean "nothing pending" and refuses, but which the contract makes an ordinary no-op.
/// <summary>Range additions and range sums in the lazy segment tree under range-add, range-sum.</summary>
/// <typeparam name="Element">An integer type, since a range add is one product where nothing rounds.</typeparam>
public sealed class LazySumSegmentTree<Element> : IRangeAddRangeQuery<Element>
    where Element : IBinaryInteger<Element>
{
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the lazy sum segment tree, or left exceeded right.";

    private readonly SegmentTree<Element, Element, RangeAddSumOperation<Element>> _tree;

    /// <inheritdoc/>
    public int Count => _tree.Count;

    /// <summary>Builds the tree over a sequence of zeros.</summary>
    /// <param name="count">The sequence's length.</param>
    public LazySumSegmentTree(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _tree = new(Enumerable.Repeat(Element.Zero, count).ToArray());
    }

    /// <inheritdoc/>
    public void RangeAdd(int left, int right, Element delta)
    {
        RangeBounds.ValidateRange(left, right, Count, RangeOutOfBoundsMessage);

        if (delta != Element.Zero)
        {
            _tree.UpdateRange(left, right, delta);
        }
    }

    /// <inheritdoc/>
    public Element Query(int left, int right) => _tree.Query(left, right);
}
