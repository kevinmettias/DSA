using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// The change goes up from where it was made. Taking the stale vertices by their place in the graph's order means that a
// vertex is reached only after everything it is made from, however many ways lead to it.
//
// Every stale vertex is repaired, whichever result was asked for. That is right when most results are read, and it has a
// price: a repair that throws stands in the way of results that have nothing to do with it.
/// <summary>Repairs everything a change reaches, children first.</summary>
public sealed class PushInOrder : IRepairSchedule
{
    private readonly List<int> _stale = [];
    private readonly HashSet<int> _isStale = [];

    /// <inheritdoc/>
    public void Stale(EditableDag graph, int vertex)
    {
        if (_isStale.Add(vertex))
        {
            _stale.Add(vertex);
        }
    }

    /// <inheritdoc/>
    public void Settle<TSettler>(EditableDag graph, int asked, TSettler settler)
        where TSettler : IVertexSettler
    {
        if (_stale.Count == 0)
        {
            return;
        }

        // Places are looked up here and not when a vertex becomes stale, because an edit in between may have moved it.
        var waiting = new Heap<(int Vertex, int Place), ByPriorityOrder<int, int>>();

        try
        {
            Take(graph, waiting);

            while (waiting.TryPeek(out var next))
            {
                settler.Settle(next.Vertex);
                waiting.TryPop(out _);
                _isStale.Remove(next.Vertex);
                Take(graph, waiting);
            }
        }
        finally
        {
            while (waiting.TryPop(out var left))
            {
                _stale.Add(left.Vertex);
            }
        }
    }

    private void Take(EditableDag graph, Heap<(int Vertex, int Place), ByPriorityOrder<int, int>> waiting)
    {
        foreach (var vertex in _stale)
        {
            waiting.Push((vertex, graph.PlaceOf(vertex)));
        }

        _stale.Clear();
    }
}
