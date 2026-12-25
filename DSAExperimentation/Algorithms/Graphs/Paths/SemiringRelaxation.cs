using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Paths;

// Bellman-Ford generalized over the algebra, as SemiringPathSearch generalizes Dijkstra: from one source,
// every vertex's best path value under a selective semiring, found by relaxing every edge in rounds
// rather than settling vertices in frontier order. A path's value is the Multiply of its edges, the
// source's is One, and a candidate replaces a known value when Add selects it over that value (the
// SemiringOrder). After the universe's vertex count less one rounds every best value that a path without
// a repeated vertex can reach is found; a further round that still improves one means a cycle improves
// a path, and the result is not final - under min-plus, a negative cycle.
//
// That last step is a proof only where Multiply is exact. Where it rounds, a cycle worth nothing can gain a last
// digit on every round, so further improvement is answered with Undecided and never with CycleImproves. The values
// are still good to rounding when no cycle improves a path: each is the rounded value of one path, added up edge by
// edge, and no error is fed back into itself the way it is between AlgebraicPathClosure's cells.
//
// Exact without SemiringPathSearch's condition: extending a path may make it better - a negative edge
// under min-plus - as long as no cycle reachable from the source does so. Max-min, or-and and max-times
// over probabilities never improve by a cycle, so they always converge.
//
// The round's own relaxations read the values it has already improved, as BellmanFord's do, and a round
// that improves nothing ends the rounds early, since no later round could. The arithmetic is the
// semiring's: under CheckedMinPlus a path sum the type cannot hold throws, where BellmanFord, which adds
// with TWeight's own operator, wraps (round 9, I4; the ledger's G6).
/// <summary>Single-source best path values over a selective semiring by relaxing every edge in rounds: Bellman-Ford's algebra.</summary>
public static class SemiringRelaxation
{
    /// <summary>Finds every vertex's best path value from the source under the semiring, by rounds of relaxation.</summary>
    /// <param name="weighted">The graph's adjacency, each edge carrying its semiring value.</param>
    /// <param name="vertices">The universe that numbers every vertex of the graph; only its vertices' edges are relaxed.</param>
    /// <param name="source">The vertex every path starts at, whose value is the semiring's One.</param>
    /// <param name="best">
    /// Receives each vertex the source reaches with its best path value; an unreached vertex has no value. Not
    /// final unless the method answers <see cref="RelaxationOutcome.Settled"/>.
    /// </param>
    /// <returns>Whether the values are final, a cycle improves a path without end, or rounding leaves that open.</returns>
    public static RelaxationOutcome FromSource<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element>(
        TWeighted weighted, TVertices vertices, TVertex source, out DenseVertexMap<TVertex, Element, TVertices> best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
    {
        best = new DenseVertexMap<TVertex, Element, TVertices>(vertices);

        return FromSource<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, DenseVertexMap<TVertex, Element, TVertices>>(
            weighted, vertices, source, best);
    }

    // The workspace form (the review of cc92615f, finding 6 and item 5): the result is the caller's map, so a
    // caller relaxing from many sources over one universe allocates it once, and a stamped map resets in
    // O(1) between runs. Rounds of relaxation need no other storage - no frontier, no settled set - so over a
    // stamped map and an element that does not allocate the whole run allocates nothing: reusable,
    // fixed-capacity, allocation-free and caller-controlled, in ARCHITECTURE.md's terms. The workspace rule
    // applies: the map starts empty; on return it holds the answer until cleared; after a run that throws
    // (a CheckedMinPlus sum the type cannot hold) it is unspecified until cleared.
    /// <summary>
    /// Finds every vertex's best path value from the source under the semiring, by rounds of relaxation, into a
    /// caller-supplied map.
    /// </summary>
    /// <param name="weighted">The graph's adjacency, each edge carrying its semiring value.</param>
    /// <param name="vertices">The universe that numbers every vertex of the graph; only its vertices' edges are relaxed.</param>
    /// <param name="source">The vertex every path starts at, whose value is the semiring's One.</param>
    /// <param name="best">
    /// A map with no value set, which the search fills: each vertex the source reaches gets its best path value,
    /// and an unreached vertex stays unset. Not final unless the method answers
    /// <see cref="RelaxationOutcome.Settled"/>.
    /// </param>
    /// <returns>Whether the values are final, a cycle improves a path without end, or rounding leaves that open.</returns>
    public static RelaxationOutcome FromSource<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, TBest>(
        TWeighted weighted, TVertices vertices, TVertex source, TBest best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        best.Set(source, TSemiring.One);

        for (var round = 0; round < vertices.Count - 1; round++)
        {
            if (!TryRelaxAll<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, TBest>(weighted, vertices, best))
            {
                return RelaxationOutcome.Settled;
            }
        }

        if (!TryRelaxAll<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, TBest>(weighted, vertices, best))
        {
            return RelaxationOutcome.Settled;
        }

        return TSemiring.MultiplyRoundoff > 0 ? RelaxationOutcome.Undecided : RelaxationOutcome.CycleImproves;
    }

    // One round over every vertex's edges, in the universe's order; true when any value improved.
    private static bool TryRelaxAll<TSemiring, TWeighted, TVertices, TVertex, TEdges, Element, TBest>(
        TWeighted weighted, TVertices vertices, TBest best)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, Element>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, Element>
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        var improved = false;

        for (var index = 0; index < vertices.Count; index++)
        {
            var vertex = vertices.VertexAt(index);

            if (!best.TryGetValue(vertex, out var value))
            {
                continue;
            }

            var edges = weighted.Successors(vertex);

            for (var i = 0; i < edges.Count; i++)
            {
                var (edgeValue, neighbor) = edges.Get(i);
                improved |= TryImprove<TSemiring, TVertex, Element, TBest>(best, neighbor, TSemiring.Multiply(value, edgeValue));
            }
        }

        return improved;
    }

    // Zero is no path at all - an edge that annihilates - so it never reaches the vertex.
    private static bool TryImprove<TSemiring, TVertex, Element, TBest>(
        TBest best, TVertex vertex, Element candidate)
        where TSemiring : struct, ISelectiveSemiring<Element>
        where TVertex : notnull
        where TBest : struct, IVertexMap<TVertex, Element>
    {
        if (EqualityComparer<Element>.Default.Equals(candidate, TSemiring.Zero))
        {
            return false;
        }

        if (best.TryGetValue(vertex, out var known) && !SemiringOrder<TSemiring, Element>.HasPriority(candidate, known))
        {
            return false;
        }

        best.Set(vertex, candidate);
        return true;
    }
}
