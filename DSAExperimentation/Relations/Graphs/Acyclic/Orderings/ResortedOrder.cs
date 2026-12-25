namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// The definition of an online order: whatever was added, the whole graph is sorted. It costs the size of the graph for each
// call, and it is what ShiftedOrder is checked against.
/// <summary>An online order that sorts the whole graph again after every addition.</summary>
public sealed class ResortedOrder : IOnlineOrder
{
    private int[] _places = [];

    /// <inheritdoc/>
    public int Count => _places.Length;

    /// <inheritdoc/>
    public int PlaceOf(int vertex) => _places[vertex];

    /// <inheritdoc/>
    public void Append() => _places = [.. _places, _places.Length];

    /// <inheritdoc/>
    public bool TryRestore<TRows, TChildren, TReaders, TParents>(
        ReadOnlySpan<(int From, int To)> added, TRows rows, TReaders readers)
        where TRows : struct, ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int>
        where TReaders : struct, ISuccessors<int, TParents>
        where TParents : struct, IChildren<int>
    {
        if (!TopologicalSort.TrySort<TRows, DenseRangeVertices, int, TChildren>(rows, new(Count), out var parentsFirst))
        {
            return false;
        }

        var places = new int[Count];

        for (var index = 0; index < parentsFirst.Count; index++)
        {
            places[parentsFirst[index]] = Count - 1 - index;
        }

        _places = places;

        return true;
    }
}
