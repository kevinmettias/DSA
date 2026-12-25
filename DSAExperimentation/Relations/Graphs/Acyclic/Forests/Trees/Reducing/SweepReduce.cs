using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Reducing;

// The cursor experiment's engine (program B, item 2; the review of cc92615f): a breadth-first reduce over a
// tree that reads each node's children with one sweep of its cursor rather than by index. It enters the
// same nodes in the same order as Reduce.Tree's breadth-first order over the same view - the cursor's order
// is the indexes' - and differs only in how children are read: k cursor steps per node where the indexed
// walk makes k fetches, each of which may itself be a walk. Tree tier: unique ancestry is what lets it keep
// no visited set. Breadth-first calls Enter only, as the indexed order does, so it refuses an algebra that
// needs Exit, and it honours StopsEarly and IsDone. Whether the sweep is faster is a measurement question, deferred; this is the correctness half.
/// <summary>A breadth-first reduce over a tree whose children views offer a one-pass cursor.</summary>
public static class SweepReduce
{
    /// <summary>Reduces every node a root reaches, breadth-first, reading each node's children with one sweep.</summary>
    /// <param name="successors">The tree.</param>
    /// <param name="root">The node the walk starts at, entered at depth 0.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every node has been entered, or when the algebra says it is done.</returns>
    public static TState BreadthFirst<TSuccessors, TVertex, TChildren, TCursor, TAlgebra, TState>(
        TSuccessors successors, TVertex root, TState seed)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, ICursorChildren<TVertex, TCursor>
        where TCursor : IChildCursor<TVertex>, allows ref struct
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
    {
        EnterOnlyOrder.Admit<TVertex, TState, TAlgebra>();

        var stops = TAlgebra.StopsEarly;

        if (stops && TAlgebra.IsDone(seed))
        {
            return seed;
        }

        var state = TAlgebra.Enter(seed, root, 0);

        if (stops && TAlgebra.IsDone(state))
        {
            return state;
        }

        var level = new Queue<(TVertex Node, int Depth)>();
        level.Enqueue((root, 0));

        while (level.TryDequeue(out var entry))
        {
            var cursor = successors.Successors(entry.Node).Sweep();

            while (cursor.TryNext(out var child))
            {
                state = TAlgebra.Enter(state, child, entry.Depth + 1);

                if (stops && TAlgebra.IsDone(state))
                {
                    return state;
                }

                level.Enqueue((child, entry.Depth + 1));
            }
        }

        return state;
    }
}
