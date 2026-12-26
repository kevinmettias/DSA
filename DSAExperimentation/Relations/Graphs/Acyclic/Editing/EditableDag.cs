using System.Runtime.InteropServices;
using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Editing;

// Each vertex is a number and has a row of children, in order; a child may stand in several slots. The parents are kept too,
// with the slot each holds the vertex in, and each slot knows its entry among the parents, so an edge is found from either
// end without a search.
//
// Edits that are made together are judged together: only the graph after the last of them has to be free of cycles. An
// exchange that would go through a cycle when made in two steps is therefore one call. When it is refused, nothing has
// changed.
//
// Such a call is told in two rounds, because what is worked out from the graph hears of it row by row, and between two rows
// it would be neither what it was nor what it should be. In the first round everything that keeps results takes note of all
// rows. Whoever is told in the second may ask any of it for a result, and may edit the graph again.
/// <summary>A directed graph without cycles whose vertices can be given other children.</summary>
/// <param name="order">Keeps the order of the vertices, and finds the cycles. It must not have any vertex yet.</param>
public sealed class EditableDag(IOnlineOrder order)
{
    private const string OrderInUseMessage = "The order already has vertices of another graph.";
    private const string RepeatedVertexMessage = "Edits that are made together must be of different vertices.";
    private const string UnknownVertexMessage = "The graph has no such vertex.";
    private const string OutsideRowMessage = "The edit goes past the end of the row.";

    private readonly IOnlineOrder _order = RequireUnused(order);
    private readonly List<List<int>> _children = [];
    private readonly List<List<(int Vertex, int Slot)>> _parents = [];

    // For each slot, where the edge stands among the child's parents.
    private readonly List<List<int>> _entries = [];

    /// <summary>Makes an empty graph whose order is repaired where an edit disturbs it.</summary>
    public EditableDag()
        : this(new ShiftedOrder())
    {
    }

    /// <summary>
    /// Tells what keeps results of the graph of each row that has changed, before anyone is told by <see cref="Changed"/>.
    /// Whoever listens here takes note and asks for no result: another keeper may not have heard of all rows yet.
    /// </summary>
    public event Action<RowChange>? Noted;

    /// <summary>
    /// Tells of each row that has changed, after all edits of a call have been made and all that keeps results of the graph
    /// has taken note of them.
    /// </summary>
    public event Action<RowChange>? Changed;

    /// <summary>Gets the number of vertices.</summary>
    public int Count => _children.Count;

    /// <summary>Gets the graph from each vertex to its children.</summary>
    public DagRows Rows => new(this);

    /// <summary>Gets the graph from each vertex to its parents, which has no cycle either.</summary>
    public DagReaders Readers => new(this);

    /// <summary>Returns the place of a vertex in an order in which every vertex comes after all of its children.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its place, until the next edit.</returns>
    public int PlaceOf(int vertex) => _order.PlaceOf(vertex);

    /// <summary>Returns the children of a vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>A view of its row.</returns>
    public ListChildren<int> ChildrenOf(int vertex) => new(_children[vertex]);

    /// <summary>Returns the children of a vertex as a list.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its row, which goes on changing with the graph.</returns>
    public IReadOnlyList<int> RowOf(int vertex) => _children[vertex];

    /// <summary>Returns the parents of a vertex.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>A view with one entry for each slot the vertex stands in.</returns>
    public ParentSlots ParentsOf(int vertex) => new(_parents[vertex]);

    /// <summary>Adds a vertex.</summary>
    /// <param name="children">Its children, which are vertices of the graph already.</param>
    /// <returns>The number of the vertex.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The graph has no such child.</exception>
    public int AddVertex(params ReadOnlySpan<int> children)
    {
        RequireVertices(children);
        var vertex = Count;
        _children.Add([]);
        _parents.Add([]);
        _entries.Add([]);
        _order.Append();
        int[] row = [.. children];
        Splice(vertex, 0, 0, row);
        Tell([new(vertex, 0, [], row)]);

        return vertex;
    }

    /// <summary>Gives a vertex another row of children.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="children">Its children from now on.</param>
    /// <returns><c>false</c> when that would close a cycle; nothing has then changed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The graph has no such vertex.</exception>
    public bool TryReplaceChildren(int vertex, params ReadOnlySpan<int> children)
    {
        RequireVertices([vertex]);
        var row = CollectionsMarshal.AsSpan(_children[vertex]);
        var before = row.CommonPrefixLength(children);
        var after = 0;

        while (after < Math.Min(row.Length, children.Length) - before && row[^(after + 1)] == children[^(after + 1)])
        {
            after++;
        }

        return TryEdit(new RowEdit(vertex, before, row.Length - before - after, [.. children[before..^after]]));
    }

    /// <summary>Makes several edits as one.</summary>
    /// <param name="edits">The edits, of different vertices.</param>
    /// <returns><c>false</c> when the graph would have a cycle after all of them; nothing has then changed.</returns>
    /// <exception cref="ArgumentException">Two edits are of the same vertex, or one goes past the end of its row.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The graph has no such vertex.</exception>
    public bool TryEdit(params ReadOnlySpan<RowEdit> edits)
    {
        RequireEdits(edits);
        var changes = new RowChange[edits.Length];
        var added = new List<(int From, int To)>();

        for (var index = 0; index < edits.Length; index++)
        {
            var (vertex, start, removedCount, children) = edits[index];
            changes[index] = new(vertex, start, _children[vertex].GetRange(start, removedCount), [.. children]);
            Splice(vertex, start, removedCount, changes[index].Added);
            added.AddRange(children.Select(child => (vertex, child)));
        }

        if (!_order.TryRestore<DagRows, ListChildren<int>, DagReaders, ParentSlots>(CollectionsMarshal.AsSpan(added), Rows, Readers))
        {
            foreach (var change in changes)
            {
                Splice(change.Vertex, change.Start, change.Added.Count, change.Removed);
            }

            return false;
        }

        Tell(changes);

        return true;
    }

    private void Tell(ReadOnlySpan<RowChange> changes)
    {
        foreach (var change in changes)
        {
            Noted?.Invoke(change);
        }

        foreach (var change in changes)
        {
            Changed?.Invoke(change);
        }
    }

    // Slots that only get another child stay where they are, so an edit that keeps the length of a row costs its own length.
    private void Splice(int vertex, int start, int removedCount, IReadOnlyList<int> added)
    {
        var row = _children[vertex];
        var entries = _entries[vertex];

        for (var slot = start; slot < start + removedCount; slot++)
        {
            Unlink(row[slot], entries[slot]);
        }

        var kept = Math.Min(removedCount, added.Count);

        for (var index = 0; index < kept; index++)
        {
            row[start + index] = added[index];
        }

        row.RemoveRange(start + kept, removedCount - kept);
        entries.RemoveRange(start + kept, removedCount - kept);
        row.InsertRange(start + kept, added.Skip(kept));
        entries.InsertRange(start + kept, Enumerable.Repeat(0, added.Count - kept));

        for (var slot = start; slot < start + added.Count; slot++)
        {
            entries[slot] = _parents[row[slot]].Count;
            _parents[row[slot]].Add((vertex, slot));
        }

        if (removedCount != added.Count)
        {
            for (var slot = start + added.Count; slot < row.Count; slot++)
            {
                _parents[row[slot]][entries[slot]] = (vertex, slot);
            }
        }
    }

    // The last entry fills the gap, and the slot it speaks of is told where it went.
    private void Unlink(int child, int entry)
    {
        var parents = _parents[child];
        var last = parents[^1];
        parents[entry] = last;
        _entries[last.Vertex][last.Slot] = entry;
        parents.RemoveAt(parents.Count - 1);
    }

    private void RequireEdits(ReadOnlySpan<RowEdit> edits)
    {
        var edited = new HashSet<int>();

        foreach (var (vertex, start, removedCount, added) in edits)
        {
            RequireVertices([vertex, .. added]);

            if (!edited.Add(vertex))
            {
                throw new ArgumentException(RepeatedVertexMessage, nameof(edits));
            }

            if (start < 0 || removedCount < 0 || start > _children[vertex].Count - removedCount)
            {
                throw new ArgumentException(OutsideRowMessage, nameof(edits));
            }
        }
    }

    private void RequireVertices(ReadOnlySpan<int> vertices)
    {
        foreach (var vertex in vertices)
        {
            if (vertex < 0 || vertex >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(vertices), vertex, UnknownVertexMessage);
            }
        }
    }

    private static IOnlineOrder RequireUnused(IOnlineOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);

        return order.Count == 0 ? order : throw new ArgumentException(OrderInUseMessage, nameof(order));
    }
}
