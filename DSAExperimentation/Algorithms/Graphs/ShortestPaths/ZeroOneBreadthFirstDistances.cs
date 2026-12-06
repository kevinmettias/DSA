using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Sequences.Deques;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// 0-1 BFS: when every edge weight is 0 or 1, the frontier never holds more than two distinct distances,
// d and d + 1, so a double-ended queue keeps it sorted without comparisons - a 0-weight successor joins
// the front beside its own distance, a 1-weight successor the back. It is Dijkstra with the priority
// queue replaced by the deque that this weight alphabet makes sufficient, O(V + E) instead of
// O(E log V).
//
// The deque is the algorithm's requirement, so it is the type argument: the endpoint contract
// IDeque says exactly "insert and remove at both ends", which is all the search asks for, and any
// witness (the circular-buffer Deque, the doubly linked LinkedDeque) gives the same distances. The
// overload without a frontier composes the circular-buffer Deque.
//
// The distances are a vertex property map (IVertexMap): the overloads that return a dictionary keep
// them in a HashVertexMap, and the map overload fills whichever map the caller supplies - a
// DenseVertexMap over a dense universe keeps one array slot per vertex and pays no hash.
//
// A vertex can be pushed more than once (once per improvement, as in Dijkstra without decrease-key);
// each entry carries the distance it was pushed at, so a stale entry is skipped when popped.
/// <summary>Single-source shortest paths over edges weighted 0 or 1, by a double-ended queue in place of a priority queue.</summary>
public static class ZeroOneBreadthFirstDistances
{
    private const int FreeStep = 0;
    private const int UnitStep = 1;

    /// <summary>Finds the shortest distance from the source to every vertex it reaches over 0- and 1-weighted edges.</summary>
    /// <param name="weighted">The graph's weighted adjacency, every edge weighing 0 or 1.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest distance.
    /// </returns>
    /// <exception cref="InvalidOperationException">An edge the search reaches weighs neither 0 nor 1.</exception>
    public static Dictionary<TVertex, int> From<TWeighted, TVertex, TEdges>(TWeighted weighted, TVertex source)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, int>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, int>
        => Search<TWeighted, TVertex, TEdges, Deque<(TVertex Vertex, int Distance)>, HashVertexMap<TVertex, int>>(
            weighted, source, new(), new()).Values;

    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches over 0- and 1-weighted edges, keeping
    /// the frontier in a caller-chosen double-ended queue.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, every edge weighing 0 or 1.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="frontier">
    /// An empty double-ended queue the search fills with (vertex, distance) entries and drains from the front; any
    /// witness of the contract gives the same distances.
    /// </param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest distance.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds entries.</exception>
    /// <exception cref="InvalidOperationException">An edge the search reaches weighs neither 0 nor 1.</exception>
    public static Dictionary<TVertex, int> From<TWeighted, TVertex, TEdges, TDeque>(
        TWeighted weighted, TVertex source, TDeque frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, int>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, int>
        where TDeque : class, IDeque<(TVertex Vertex, int Distance)>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException("The frontier must start empty.", nameof(frontier));
        }

        return Search<TWeighted, TVertex, TEdges, TDeque, HashVertexMap<TVertex, int>>(
            weighted, source, frontier, new()).Values;
    }

    /// <summary>
    /// Fills a caller-supplied distance map with the shortest distance from the source to every vertex it reaches
    /// over 0- and 1-weighted edges, keeping the frontier in a caller-chosen double-ended queue.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, every edge weighing 0 or 1.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="frontier">An empty double-ended queue the search fills and drains from the front.</param>
    /// <param name="distances">
    /// A map with no value set, which the search fills: each vertex reachable from <paramref name="source"/>, the
    /// source itself at zero, gets its shortest distance, and an unreached vertex stays unset.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds entries.</exception>
    /// <exception cref="InvalidOperationException">An edge the search reaches weighs neither 0 nor 1.</exception>
    public static void From<TWeighted, TVertex, TEdges, TDeque, TDistances>(
        TWeighted weighted, TVertex source, TDeque frontier, TDistances distances)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, int>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, int>
        where TDeque : class, IDeque<(TVertex Vertex, int Distance)>
        where TDistances : struct, IVertexMap<TVertex, int>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException("The frontier must start empty.", nameof(frontier));
        }

        _ = Search<TWeighted, TVertex, TEdges, TDeque, TDistances>(weighted, source, frontier, distances);
    }

    private static TDistances Search<TWeighted, TVertex, TEdges, TDeque, TDistances>(
        TWeighted weighted, TVertex source, TDeque frontier, TDistances distances)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, int>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, int>
        where TDeque : class, IDeque<(TVertex Vertex, int Distance)>
        where TDistances : struct, IVertexMap<TVertex, int>
    {
        distances.Set(source, 0);
        frontier.PushFront((source, 0));

        while (frontier.TryPopFront(out var entry))
        {
            if (distances.TryGetValue(entry.Vertex, out var settled) && entry.Distance == settled)
            {
                Relax<TWeighted, TVertex, TEdges, TDeque, TDistances>(weighted, entry, distances, frontier);
            }
        }

        return distances;
    }

    private static void Relax<TWeighted, TVertex, TEdges, TDeque, TDistances>(
        TWeighted weighted, (TVertex Vertex, int Distance) entry, TDistances distances, TDeque frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, int>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, int>
        where TDeque : class, IDeque<(TVertex Vertex, int Distance)>
        where TDistances : struct, IVertexMap<TVertex, int>
    {
        var edges = weighted.Successors(entry.Vertex);

        for (var i = 0; i < edges.Count; i++)
        {
            var (weight, neighbor) = edges.Get(i);
            var candidate = entry.Distance + StepOf(weight);

            if (distances.TryGetValue(neighbor, out var known) && known <= candidate)
            {
                continue;
            }

            distances.Set(neighbor, candidate);

            if (weight == FreeStep)
            {
                frontier.PushFront((neighbor, candidate));
            }
            else
            {
                frontier.PushBack((neighbor, candidate));
            }
        }
    }

    private static int StepOf(int weight) => weight is FreeStep or UnitStep
        ? weight
        : throw new InvalidOperationException($"0-1 BFS needs every edge weight to be 0 or 1; found {weight}.");
}
