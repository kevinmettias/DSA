using DSAExperimentation.Relations.Graphs.Acyclic.Editing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// Keeping results has two halves that do not depend on each other. The schedule decides which vertices are repaired and
// when: all that a change reaches, or only those the asked one is made from. The repair decides what is done at one of
// them. This type holds the results and carries the news between the two.
//
// A vertex that comes out the same tells nobody, and the change ends there. Its parents may still have to be repaired for
// another reason, so hearing nothing says that this child is as it was and not that the parent is up to date.
//
// When a repair throws, the vertices repaired before it keep their new results and the others stay stale. No result that
// depends on a stale vertex is given out: asking for it tries again.
/// <summary>Keeps the results of a fold and repairs those a change of the graph reaches.</summary>
/// <typeparam name="TResult">The result of a vertex.</typeparam>
/// <typeparam name="TRepair">What is done at one vertex.</typeparam>
/// <typeparam name="TSchedule">Which vertices are repaired, and in what order.</typeparam>
public sealed class MaintainedFold<TResult, TRepair, TSchedule> : IMaintainedFold<TResult>, IVertexSettler
    where TRepair : class, IVertexRepair<TResult>
    where TSchedule : class, IRepairSchedule, new()
{
    private readonly EditableDag _graph;
    private readonly TRepair _repair;
    private readonly IEqualityComparer<TResult> _comparer;
    private readonly TSchedule _schedule = new();
    private readonly List<TResult> _results = [];

    /// <summary>Starts to keep the results of a graph. Nothing is computed until a result is asked for.</summary>
    /// <param name="graph">The graph, which may have vertices already.</param>
    /// <param name="repair">What is done at one vertex; used by this fold alone.</param>
    /// <param name="comparer">Says when a result came out the same. Two it calls equal must do equally well everywhere.</param>
    public MaintainedFold(EditableDag graph, TRepair repair, IEqualityComparer<TResult>? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(repair);
        (_graph, _repair, _comparer) = (graph, repair, comparer ?? EqualityComparer<TResult>.Default);
        _results.AddRange(Enumerable.Repeat(repair.Unset, graph.Count));

        for (var vertex = 0; vertex < graph.Count; vertex++)
        {
            Follow(new(vertex, 0, [], graph.RowOf(vertex)));
        }

        graph.Changed += Follow;
    }

    /// <inheritdoc/>
    public TResult ResultAt(int vertex)
    {
        _schedule.Settle(_graph, vertex, this);

        return _results[vertex];
    }

    /// <inheritdoc/>
    public void Refresh(int vertex)
    {
        _repair.Refresh(vertex);
        _schedule.Stale(_graph, vertex);
    }

    void IVertexSettler.Settle(int vertex)
    {
        var before = _results[vertex];
        var after = _repair.Repair(vertex, before, new(_graph.RowOf(vertex), _results));

        if (_comparer.Equals(before, after))
        {
            return;
        }

        _results[vertex] = after;
        var parents = _graph.ParentsOf(vertex);

        for (var index = 0; index < parents.Count; index++)
        {
            var (parent, slot) = parents.At(index);
            _repair.ChildChanged(parent, slot, before, after);
            _schedule.Stale(_graph, parent);
        }
    }

    private void Follow(RowChange change)
    {
        if (change.Vertex == _results.Count)
        {
            _results.Add(_repair.Unset);
        }

        _repair.RowChanged(change.Vertex, change.Start, new(change.Removed, _results), new(change.Added, _results));
        _schedule.Stale(_graph, change.Vertex);
    }
}
