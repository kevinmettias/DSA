using System.Numerics;
using DSAExperimentation.DataStructures.Graphs;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Relaxes ShortestPath.cs's own non-negative-edge-weight law: Dijkstra/AStar are wrong (not
// merely slow) once a negative weight is reachable, because their "settled" node is assumed
// final the moment it's popped. Bellman-Ford makes no such assumption - it relaxes every edge
// on every round instead of relying on a frontier order - which is exactly what lets it accept
// negative weights and, as a direct consequence of the same round-bound, detect a negative
// cycle rather than loop or mis-answer.
//
// Path sums must fit TWeight, as in ShortestPath: the relaxation adds unchecked, so an integer sum
// past either end of the type wraps - past the maximum to a large negative distance, past the
// minimum to a large positive one - and the comparison then trusts the wrapped value.
//
// Doesn't share Dijkstra/AStar's Explore/Traverse/RelaxNeighbors engine - there's no priority
// queue, no settled set, no single shared "one algorithm, one injected axis" shape to close
// over (contrast ShortestPath.cs's own AStar-is-Dijkstra-closed-over-a-heuristic framing) - so
// this stays its own file/class rather than a third method on ShortestPath, even though it
// reuses ShortestPath's own IEdges contract unchanged.
//
// The adjacency arrives as a TWeighted value, the instance shape of IEdgeTopology, so a weighted
// topology that carries its context reaches the same body; the static overloads hand it
// default(StaticWeightedSuccessors<...>). The vertex is TVertex : notnull, so a value vertex's
// distance map is keyed by EqualityComparer<TVertex>.Default with no boxed key.
//
// vertices must enumerate the graph's complete vertex set, not merely nodes reachable from
// source - the same precondition shape TopologicalSort.TrySort has for its own `nodes`
// parameter. It bounds relaxation at exactly |V| - 1 rounds and is what makes a further-
// improving round mean "negative cycle," not "graph incomplete." Unlike TrySort, an omitted
// vertex here can only ever under-report: CollectEdges only ever walks `vertices`, so a missing
// vertex just means its own outgoing edges are never considered, never a spurious cycle report.
/// <summary>Single-source shortest distances with negative edge weights allowed, by Bellman-Ford.</summary>
public static class BellmanFord
{
    /// <summary>Computes the shortest distance from a source to every vertex it reaches.</summary>
    /// <param name="vertices">
    /// Every vertex of the graph, not only those the source reaches; one left out has its outgoing edges
    /// ignored.
    /// </param>
    /// <param name="source">The vertex distances are measured from.</param>
    /// <param name="distances">
    /// Receives each reached vertex's distance, with the source at zero and unreached vertices left out.
    /// </param>
    /// <returns>
    /// True when no negative cycle is reachable from the source; false when one is, and the distances are
    /// then not reliable.
    /// </returns>
    public static bool TryComputeDistances<TNode, TTopology, TEdges, TWeight>(
        IEnumerable<TNode> vertices, TNode source, out Dictionary<TNode, TWeight> distances)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>
        => TryComputeDistancesCore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight>(
            default, vertices, source, out distances);

    /// <summary>Computes the shortest distance from a source to every vertex it reaches, given the graph's universe.</summary>
    /// <param name="vertices">Every vertex of the graph, as its own universe; one left out has its outgoing edges ignored.</param>
    /// <param name="source">The vertex distances are measured from, which must be a vertex of the universe.</param>
    /// <param name="distances">
    /// Receives each reached vertex's distance, with the source at zero and unreached vertices left out.
    /// </param>
    /// <returns>
    /// True when no negative cycle is reachable from the source; false when one is, and the distances are
    /// then not reliable.
    /// </returns>
    public static bool TryComputeDistances<TVertices, TNode, TTopology, TEdges, TWeight>(
        TVertices vertices, TNode source, out Dictionary<TNode, TWeight> distances)
        where TVertices : struct, IVertices<TNode>
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>
        => TryComputeDistances<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TVertices, TNode, TEdges, TWeight>(
            default, vertices, source, out distances);

    /// <summary>Computes the shortest distance from a source to every vertex it reaches, given the weighted adjacency.</summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">Every vertex of the graph, as its own universe; one left out has its outgoing edges ignored.</param>
    /// <param name="source">The vertex distances are measured from, which must be a vertex of the universe.</param>
    /// <param name="distances">
    /// Receives each reached vertex's distance, with the source at zero and unreached vertices left out.
    /// </param>
    /// <returns>
    /// True when no negative cycle is reachable from the source; false when one is, and the distances are
    /// then not reliable.
    /// </returns>
    public static bool TryComputeDistances<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices, TVertex source, out Dictionary<TVertex, TWeight> distances)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>
        => TryComputeDistancesCore<TWeighted, TVertex, TEdges, TWeight>(
            weighted, Enumerate<TVertex, TVertices>(vertices), source, out distances);

    private static bool TryComputeDistancesCore<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, IEnumerable<TVertex> vertices, TVertex source, out Dictionary<TVertex, TWeight> distances)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>
    {
        var vertexList = vertices.ToList();
        var edges = CollectEdges<TWeighted, TVertex, TEdges, TWeight>(weighted, vertexList);

        distances = new Dictionary<TVertex, TWeight> { [source] = TWeight.Zero };

        for (var round = 0; round < vertexList.Count - 1; round++)
        {
            TryRelaxAll(edges, distances);
        }

        // A distance can still improve on this extra round only if some cycle on the path
        // to it keeps paying off forever - the definition of a negative cycle reachable from
        // source. When one is, this check has relaxed distances one round past the |V| - 1
        // guaranteed-valid ones - a wrong/incomplete answer, not an exception, the same shape
        // TrySort's own false case already establishes.
        return !TryRelaxAll(edges, distances);
    }

    // Returns whether any edge still improved a known distance - true here (on the |V|th call)
    // is the negative-cycle signal; on every earlier call the return value is unused. The `Try`
    // is the attempt-returns-success convention: every round mutates `distances`, and the bool
    // is whether the attempt found anything left to improve.
    private static bool TryRelaxAll<TVertex, TWeight>(
        List<(TVertex From, TVertex To, TWeight Weight)> edges, Dictionary<TVertex, TWeight> distances)
        where TVertex : notnull
        where TWeight : INumber<TWeight>
    {
        var improved = false;

        foreach (var (from, to, weight) in edges)
        {
            if (!distances.TryGetValue(from, out var known))
            {
                continue;
            }

            var candidate = known + weight;

            if (!distances.TryGetValue(to, out var existing) || candidate < existing)
            {
                distances[to] = candidate;
                improved = true;
            }
        }

        return improved;
    }

    private static List<(TVertex From, TVertex To, TWeight Weight)> CollectEdges<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, List<TVertex> vertices)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
    {
        var edges = new List<(TVertex From, TVertex To, TWeight Weight)>();

        foreach (var vertex in vertices)
        {
            var neighbors = weighted.Successors(vertex);

            for (var i = 0; i < neighbors.Count; i++)
            {
                var (weight, neighbor) = neighbors.Get(i);
                edges.Add((vertex, neighbor, weight));
            }
        }

        return edges;
    }

    // A universe's indices are its enumeration: one vertex per index below Count, in its order.
    private static IEnumerable<TVertex> Enumerate<TVertex, TVertices>(TVertices vertices)
        where TVertex : notnull
        where TVertices : struct, IVertices<TVertex>
    {
        for (var index = 0; index < vertices.Count; index++)
        {
            yield return vertices.VertexAt(index);
        }
    }
}
