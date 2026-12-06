using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Point-to-point unweighted distance by two breadth-first searches that meet in the middle: one forward
// from the source over ISuccessors, one backward from the target over IPredecessors (the contract's first
// algorithmic consumer). Each step expands whichever frontier is smaller, a whole level at a time, so
// with branching factor b and distance d the work is about 2 b^(d/2) instead of b^d - the alternative
// strategy to BreadthFirstDistances.To, which searches from one end.
//
// The first meeting answers. Expanding this side to depth d while the other has finished depth R, with
// no meeting before, means the distance is at least d + R - a shorter path would put a vertex inside both
// searches already. A meeting through a vertex the other side reached at depth r <= R totals d + r, at
// most d + R, so every meeting in the level totals exactly d + R and the first is final. IPredecessors' law - exactly the vertices whose
// successors include a vertex - is what makes the backward search the forward one reversed.
/// <summary>The fewest edges from a source to a target, by breadth-first searches from both ends that meet in the middle.</summary>
public static class BidirectionalDistance
{
    /// <summary>Finds the fewest edges on a path from the source to the target.</summary>
    /// <param name="successors">The graph's forward adjacency.</param>
    /// <param name="predecessors">The same graph's reverse adjacency, agreeing with <paramref name="successors"/>.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at.</param>
    /// <returns>The fewest edges, 0 when the two are the same vertex, or <c>null</c> when the target is unreachable.</returns>
    public static int? Between<TSuccessors, TPredecessors, TVertex, TChildren, TParents>(
        TSuccessors successors, TPredecessors predecessors, TVertex source, TVertex target)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TPredecessors : struct, IPredecessors<TVertex, TParents>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TParents : struct, IChildren<TVertex>
    {
        if (EqualityComparer<TVertex>.Default.Equals(source, target))
        {
            return 0;
        }

        var forward = new Side<TVertex>(source);
        var backward = new Side<TVertex>(target);

        while (forward.Frontier.Count > 0 && backward.Frontier.Count > 0)
        {
            var met = forward.Frontier.Count <= backward.Frontier.Count
                ? ExpandLevel<TVertex, TChildren, Forward<TSuccessors, TVertex, TChildren>>(forward, backward, new(successors))
                : ExpandLevel<TVertex, TParents, Backward<TPredecessors, TVertex, TParents>>(backward, forward, new(predecessors));

            if (met is not null)
            {
                return met;
            }
        }

        return null;
    }

    // Expands one level of a side, returning the total distance at the first vertex the other side has
    // already reached, or null when the level meets nothing.
    private static int? ExpandLevel<TVertex, TNeighbors, TStep>(Side<TVertex> side, Side<TVertex> other, TStep step)
        where TVertex : notnull
        where TNeighbors : struct, IChildren<TVertex>
        where TStep : struct, IStep<TVertex, TNeighbors>
    {
        var next = new List<TVertex>();

        foreach (var vertex in side.Frontier)
        {
            var depth = side.Distance[vertex] + 1;
            var neighbors = step.Neighbors(vertex);

            for (var i = 0; i < neighbors.Count; i++)
            {
                var neighbor = neighbors.Get(i);

                if (!side.Distance.TryAdd(neighbor, depth))
                {
                    continue;
                }

                next.Add(neighbor);

                if (other.Distance.TryGetValue(neighbor, out var remaining))
                {
                    return depth + remaining;
                }
            }
        }

        side.Frontier = next;
        return null;
    }

    // Which way a side steps - along successors from the source, along predecessors from the target - as a
    // struct witness, so each neighbor lookup is a constrained call rather than a delegate invocation.
    private interface IStep<TVertex, TNeighbors>
        where TNeighbors : struct, IChildren<TVertex>
    {
        TNeighbors Neighbors(TVertex vertex);
    }

    private readonly struct Forward<TSuccessors, TVertex, TChildren>(TSuccessors successors) : IStep<TVertex, TChildren>
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
    {
        private readonly TSuccessors _successors = successors;

        public TChildren Neighbors(TVertex vertex) => _successors.Successors(vertex);
    }

    private readonly struct Backward<TPredecessors, TVertex, TParents>(TPredecessors predecessors) : IStep<TVertex, TParents>
        where TPredecessors : struct, IPredecessors<TVertex, TParents>
        where TVertex : notnull
        where TParents : struct, IChildren<TVertex>
    {
        private readonly TPredecessors _predecessors = predecessors;

        public TParents Neighbors(TVertex vertex) => _predecessors.Predecessors(vertex);
    }

    // One end's search: the distance to every vertex it has reached, and the level it expands next.
    private sealed class Side<TVertex>(TVertex start)
        where TVertex : notnull
    {
        public Dictionary<TVertex, int> Distance { get; } = new() { [start] = 0 };

        public List<TVertex> Frontier { get; set; } = [start];
    }
}
