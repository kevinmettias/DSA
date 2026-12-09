using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The general point-add range query (program S; the injected arm of IPointAddRangeQuery): any point-assign range
// query, its type a type argument, made to accumulate - an addition reads the position's value and assigns it
// combined with the delta, two O(log n) operations where the Fenwick tree's add is one. Every IPointAssignRangeQuery
// the library has - the segment tree in either configuration, the dedicated sum segment tree, the bottom-up tree -
// becomes a point-add structure without one of its own, so each serves wherever the rectangle rows, the difference
// trees and coverage counts take a point-add structure.
/// <summary>Any point-assign range query, accumulating by reading a position and assigning it combined.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOperation">The monoid a delta combines under, the tree's own.</typeparam>
/// <typeparam name="TTree">The point-assign range query.</typeparam>
public sealed class PointAssignAsPointAdd<Element, TOperation, TTree> : IPointAddRangeQuery<Element>
    where TOperation : struct, IMonoid<Element>
    where TTree : IPointAssignRangeQuery<Element>
{
    private readonly TTree _tree;

    /// <inheritdoc/>
    public int Count => _tree.Count;

    /// <summary>Wraps a point-assign range query, which this then owns.</summary>
    /// <param name="tree">The tree, combining under TOperation.</param>
    public PointAssignAsPointAdd(TTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        _tree = tree;
    }

    /// <inheritdoc/>
    public void Add(int index, Element delta)
    {
        var current = _tree.Query(index, index);
        var combined = TOperation.Combine(current, delta);
        _tree.Update(index, combined);
    }

    /// <inheritdoc/>
    public Element Query(int left, int right) => _tree.Query(left, right);
}
