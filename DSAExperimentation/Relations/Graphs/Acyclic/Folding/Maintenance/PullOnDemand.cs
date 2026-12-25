using DSAExperimentation.Relations.Graphs.Acyclic.Editing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// A change only leaves marks: the vertex itself is stale, and everything above it may be. The work is done when a result is
// asked for, and only below the vertex that was asked for. A vertex that may be stale is settled by seeing to its children
// first. If one of them comes out different it says so and the vertex is stale; if none does, it is up to date unseen.
//
// Whatever is marked has only marked vertices above it. So a walk that meets a mark can stop, and a vertex without one
// needs no look at what is below.
/// <summary>Repairs only what the asked result is made from.</summary>
public sealed class PullOnDemand : IRepairSchedule
{
    private readonly Dictionary<int, Mark> _marks = [];

    private enum Mark
    {
        // Something below it is stale.
        MayBeStale,
        IsStale,
    }

    /// <inheritdoc/>
    public void Stale(EditableDag graph, int vertex)
    {
        var isMarked = _marks.ContainsKey(vertex);
        _marks[vertex] = Mark.IsStale;

        if (isMarked)
        {
            return;
        }

        var toLeave = new Stack<int>([vertex]);

        while (toLeave.TryPop(out var marked))
        {
            var parents = graph.ParentsOf(marked);

            for (var index = 0; index < parents.Count; index++)
            {
                if (_marks.TryAdd(parents.Get(index), Mark.MayBeStale))
                {
                    toLeave.Push(parents.Get(index));
                }
            }
        }
    }

    /// <inheritdoc/>
    public void Settle<TSettler>(EditableDag graph, int asked, TSettler settler)
        where TSettler : IVertexSettler
    {
        var open = new Stack<(int Vertex, int Slot)>();

        if (_marks.ContainsKey(asked))
        {
            open.Push((asked, 0));
        }

        while (open.TryPop(out var top))
        {
            var children = graph.ChildrenOf(top.Vertex);
            var slot = top.Slot;

            while (slot < children.Count && !_marks.ContainsKey(children.Get(slot)))
            {
                slot++;
            }

            if (slot < children.Count)
            {
                open.Push((top.Vertex, slot + 1));
                open.Push((children.Get(slot), 0));
                continue;
            }

            if (_marks[top.Vertex] == Mark.IsStale)
            {
                settler.Settle(top.Vertex);
            }

            _marks.Remove(top.Vertex);
        }
    }
}
