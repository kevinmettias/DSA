namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// Pearce and Kelly's algorithm. An edge whose child already comes before its parent needs nothing. Otherwise only the places
// between the two can be wrong, and among those only the vertices below the child and the ones above the parent have to
// move. They share out the places they held, those below first, and nobody else notices.
//
// Several edges that arrive together are taken one after the other. The ones still to come are in the graph already, and a
// search tells them by their direction: an edge that goes up in the order has not been dealt with, so it is passed over.
// A cycle is found when the last of its edges is dealt with.
/// <summary>An online order that moves only the vertices an added edge puts in the wrong place.</summary>
public sealed class ShiftedOrder : IOnlineOrder
{
    private readonly List<int> _places = [];

    // The vertices the current call has moved, with the places they had, so that a refusal can put them back.
    private readonly List<(int Vertex, int Place)> _moved = [];

    /// <inheritdoc/>
    public int Count => _places.Count;

    /// <inheritdoc/>
    public int PlaceOf(int vertex) => _places[vertex];

    /// <inheritdoc/>
    public void Append() => _places.Add(_places.Count);

    /// <inheritdoc/>
    public bool TryRestore<TRows, TChildren, TReaders, TParents>(
        ReadOnlySpan<(int From, int To)> added, TRows rows, TReaders readers)
        where TRows : struct, ISuccessors<int, TChildren>
        where TChildren : struct, IChildren<int>
        where TReaders : struct, ISuccessors<int, TParents>
        where TParents : struct, IChildren<int>
    {
        _moved.Clear();

        foreach (var (from, to) in added)
        {
            if (_places[to] < _places[from])
            {
                continue;
            }

            var below = Reach<TRows, TChildren>(to, from, rows);

            if (below.Contains(from))
            {
                PutBack();

                return false;
            }

            Share(below, Reach<TReaders, TParents>(from, to, readers));
        }

        return true;
    }

    // What can be reached from a vertex without turning back in the order and without passing the place of the goal. Down
    // from the child that is what has to come before the parent, and up from the parent what has to come after the child.
    private List<int> Reach<TRelation, TNeighbours>(int start, int goal, TRelation relation)
        where TRelation : struct, ISuccessors<int, TNeighbours>
        where TNeighbours : struct, IChildren<int>
    {
        var towardsGoal = _places[goal].CompareTo(_places[start]);
        var reached = new List<int> { start };
        var seen = new HashSet<int> { start };

        for (var index = 0; index < reached.Count; index++)
        {
            var neighbours = relation.Successors(reached[index]);

            for (var slot = 0; slot < neighbours.Count; slot++)
            {
                var next = neighbours.Get(slot);
                var isOnward = _places[next].CompareTo(_places[reached[index]]) == towardsGoal;

                if (isOnward && _places[goal].CompareTo(_places[next]) != -towardsGoal && seen.Add(next))
                {
                    reached.Add(next);
                }
            }
        }

        return reached;
    }

    private void Share(List<int> below, List<int> above)
    {
        int[] moving = [.. below.OrderBy(PlaceOf), .. above.OrderBy(PlaceOf)];
        int[] places = [.. moving.Select(PlaceOf).Order()];

        for (var index = 0; index < moving.Length; index++)
        {
            _moved.Add((moving[index], _places[moving[index]]));
            _places[moving[index]] = places[index];
        }
    }

    // The last move first, because one call can move a vertex more than once.
    private void PutBack()
    {
        for (var index = _moved.Count - 1; index >= 0; index--)
        {
            _places[_moved[index].Vertex] = _moved[index].Place;
        }
    }
}
