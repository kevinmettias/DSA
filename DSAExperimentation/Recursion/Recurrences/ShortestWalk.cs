using System.Numerics;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Recursion.Recurrences;

// The least weight of a walk of at most so many edges, as a memoized recurrence: from the goal it is zero, and from
// anywhere else, with an edge to spare, it is the best over the edges out of the vertex of that edge's weight and
// the least weight from its end with one edge fewer. The edges left are part of the state, so no state can recur
// below itself and a cycle in the graph does no harm.
//
// This is what shortest-path search refines. A shortest path visits no vertex twice when no cycle weighs less than
// nothing, so with one edge fewer than there are vertices this answers what ShortestPath answers, at one state per
// vertex and per edge left instead of one per vertex. What it costs buys two answers Dijkstra's search cannot give:
// the best walk of at most a given number of edges, and an answer under weights below zero.
/// <summary>The least weight of a walk between two vertices, given the most edges it may take.</summary>
public static class ShortestWalk
{
    /// <summary>Finds the least weight of a walk from one vertex to another of at most some number of edges.</summary>
    /// <typeparam name="TWeighted">How a vertex's outgoing edges are found.</typeparam>
    /// <typeparam name="TVertex">The vertex type.</typeparam>
    /// <typeparam name="TEdges">The outgoing edges of one vertex.</typeparam>
    /// <typeparam name="TWeight">The weight type.</typeparam>
    /// <param name="weighted">The outgoing edges.</param>
    /// <param name="start">Where the walk starts.</param>
    /// <param name="goal">Where it must end.</param>
    /// <param name="mostEdges">The most edges it may take; the recursion goes as deep.</param>
    /// <param name="weight">The least weight, when there is a walk.</param>
    /// <returns>Whether any walk that short reaches the goal.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="mostEdges"/> is negative.</exception>
    public static bool TryFindWeight<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertex start, TVertex goal, int mostEdges, out TWeight weight)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(mostEdges);

        var best = Memoizer.Memoize((start, mostEdges), new Walks<TWeighted, TVertex, TEdges, TWeight>(weighted, goal));
        weight = best.Weight;

        return best.IsFound;
    }

    // A vertex and the edges still allowed, to whether the goal can be reached and at what least weight.
    private sealed class Walks<TWeighted, TVertex, TEdges, TWeight>(TWeighted weighted, TVertex goal)
        : IRecurrence<(TVertex From, int EdgesLeft), (bool IsFound, TWeight Weight)>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>
    {
        public (bool IsFound, TWeight Weight) Replay(
            (TVertex From, int EdgesLeft) state, IRecurrence<(TVertex From, int EdgesLeft), (bool IsFound, TWeight Weight)> rest)
        {
            var best = (IsFound: EqualityComparer<TVertex>.Default.Equals(state.From, goal), Weight: TWeight.Zero);

            if (state.EdgesLeft == 0)
            {
                return best;
            }

            var edges = weighted.Successors(state.From);

            for (var index = 0; index < edges.Count; index++)
            {
                var (weight, target) = edges.Get(index);
                var onward = rest.Replay((target, state.EdgesLeft - 1), rest);

                if (onward.IsFound && (!best.IsFound || weight + onward.Weight < best.Weight))
                {
                    best = (true, weight + onward.Weight);
                }
            }

            return best;
        }
    }
}
