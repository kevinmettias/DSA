using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// Between the other two. A largest value cannot be taken out of a largest value, so AddDifferences does not apply, and
// RecombineChildren reads every child although one has changed. A balanced tree over the slots brings that down to the
// logarithm of their number, for any way of combining that may be bracketed differently; their order is kept.
//
// It keeps the results of SumWithChildren over the same values.
/// <summary>Repairs a combination of many children by keeping a segment tree over them.</summary>
/// <typeparam name="Element">The result of a vertex.</typeparam>
/// <typeparam name="TMonoid">How results are combined.</typeparam>
/// <param name="ownValue">What a vertex puts before the results of its children.</param>
public sealed class KeepChildTree<Element, TMonoid>(Func<int, Element> ownValue) : IVertexRepair<Element>
    where TMonoid : struct, IMonoid<Element>
{
    // No tree means that the row has another length, and the next repair builds one over it.
    private readonly List<BottomUpSegmentTree<Element, TMonoid>?> _trees = [];

    /// <summary>Gets the neutral element.</summary>
    public Element Unset => TMonoid.Identity;

    /// <inheritdoc/>
    public void RowChanged(int vertex, int start, RowResults<Element> removed, RowResults<Element> added)
    {
        if (vertex == _trees.Count)
        {
            _trees.Add(null);
        }

        if (removed.Count != added.Count)
        {
            _trees[vertex] = null;
        }

        for (var index = 0; index < added.Count; index++)
        {
            _trees[vertex]?.Update(start + index, added.Get(index));
        }
    }

    /// <inheritdoc/>
    public void ChildChanged(int vertex, int slot, Element before, Element after) => _trees[vertex]?.Update(slot, after);

    /// <inheritdoc/>
    public void Refresh(int vertex)
    {
    }

    /// <inheritdoc/>
    public Element Repair(int vertex, Element before, RowResults<Element> children)
    {
        if (children.Count == 0)
        {
            return ownValue(vertex);
        }

        _trees[vertex] ??= new([.. Enumerable.Range(0, children.Count).Select(children.Get)]);

        return TMonoid.Combine(ownValue(vertex), _trees[vertex]!.Query(0, children.Count - 1));
    }
}
