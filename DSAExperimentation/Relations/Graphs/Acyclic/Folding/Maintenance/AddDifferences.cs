using DSAExperimentation.Operations.Monoids.Groups;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// When the results form a group whose order of combining does not matter, a sum follows a change of one term without the
// others: take the old term out and put the new one in. What a vertex hears is added up as such differences, so ten changes
// that cancel leave nothing to do, and a vertex with a million children costs no more than one with two.
//
// It keeps the results of SumWithChildren over the same values.
/// <summary>Repairs a sum by adding what has changed since the last time.</summary>
/// <typeparam name="Element">The result of a vertex.</typeparam>
/// <typeparam name="TGroup">How results are added and taken away.</typeparam>
/// <param name="ownValue">What a vertex adds to the results of its children.</param>
public sealed class AddDifferences<Element, TGroup>(Func<int, Element> ownValue) : IVertexRepair<Element>
    where TGroup : struct, IAbelianGroup<Element>
{
    private readonly List<Element> _ownValues = [];
    private readonly List<Element> _differences = [];

    /// <summary>Gets the neutral element, to which the first repair adds everything.</summary>
    public Element Unset => TGroup.Identity;

    /// <inheritdoc/>
    public void RowChanged(int vertex, int start, RowResults<Element> removed, RowResults<Element> added)
    {
        if (vertex == _differences.Count)
        {
            _ownValues.Add(TGroup.Identity);
            _differences.Add(TGroup.Identity);
            Refresh(vertex);
        }

        for (var index = 0; index < removed.Count; index++)
        {
            Add(vertex, TGroup.Invert(removed.Get(index)));
        }

        for (var index = 0; index < added.Count; index++)
        {
            Add(vertex, added.Get(index));
        }
    }

    /// <inheritdoc/>
    public void ChildChanged(int vertex, int slot, Element before, Element after) =>
        Add(vertex, TGroup.Combine(after, TGroup.Invert(before)));

    /// <inheritdoc/>
    public void Refresh(int vertex)
    {
        var ownBefore = _ownValues[vertex];
        _ownValues[vertex] = ownValue(vertex);
        Add(vertex, TGroup.Combine(_ownValues[vertex], TGroup.Invert(ownBefore)));
    }

    /// <inheritdoc/>
    public Element Repair(int vertex, Element before, RowResults<Element> children)
    {
        var after = TGroup.Combine(before, _differences[vertex]);
        _differences[vertex] = TGroup.Identity;

        return after;
    }

    private void Add(int vertex, Element difference) => _differences[vertex] = TGroup.Combine(_differences[vertex], difference);
}
