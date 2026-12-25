using System.Numerics;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Dijkstra's textbook decrease-key form, the alternative strategy to the shared lazy core in
// ShortestPath.cs: the frontier is an IndexedHeap keyed by the universe's dense index, holding each
// unsettled vertex once at its best known distance and lowering it in place, so the heap never exceeds
// the vertex count and no stale entry is ever popped and skipped. The lazy core pushes a fresh entry per
// improvement instead - a heap up to the edge count, but any priority queue will do - which is why it is
// the general engine and this is the specialized form, for a dense universe only. Both settle vertices
// in the same order and give the same distances; non-negative weights are the caller's precondition, as
// for every Dijkstra here.
//
// The frontier is a dimension of its own (program S, S7): the second form takes any empty
// IIndexedPriorityQueue keyed by the universe's index - IndexedHeap with its arrays, KeyedIndexedHeap with
// its per-key state in caller-chosen property maps - and the first is that form closed over a fresh
// IndexedHeap, as it always was.
public static partial class ShortestPath
{
    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches by decrease-key Dijkstra over a dense
    /// universe, correct only when no edge weight is negative.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <returns>
    /// A map giving each vertex reachable from <paramref name="source"/>, the source itself at zero, its shortest
    /// distance; a vertex the source does not reach has no value.
    /// </returns>
    public static DenseVertexMap<TVertex, TWeight, TVertices> DijkstraByDecreaseKey<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices, TVertex source)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        => DijkstraByDecreaseKey<TWeighted, TVertices, TVertex, TEdges, TWeight, IndexedHeap<TWeight, MinHeapOrder<TWeight>>>(
            weighted, vertices, source, new IndexedHeap<TWeight, MinHeapOrder<TWeight>>(vertices.Count));

    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches by decrease-key Dijkstra over a dense
    /// universe, drawing vertices from a caller-supplied indexed priority queue; correct only when no edge weight is
    /// negative.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="frontier">
    /// An empty queue that accepts every index of the universe as a key, which the search fills and leaves empty.
    /// </param>
    /// <returns>
    /// A map giving each vertex reachable from <paramref name="source"/>, the source itself at zero, its shortest
    /// distance; a vertex the source does not reach has no value.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> holds keys.</exception>
    public static DenseVertexMap<TVertex, TWeight, TVertices> DijkstraByDecreaseKey<TWeighted, TVertices, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertices vertices, TVertex source, TFrontier frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        QueueWorkspace.RequireEmptyFrontier(frontier.Count, nameof(frontier));

        var distances = new DenseVertexMap<TVertex, TWeight, TVertices>(vertices);
        var settled = new bool[vertices.Count];
        frontier.Push(vertices.IndexOf(source), TWeight.Zero);

        while (frontier.TryPop(out var index, out var distance))
        {
            settled[index] = true;
            var vertex = vertices.VertexAt(index);
            distances.Set(vertex, distance);

            var edges = weighted.Successors(vertex);

            for (var i = 0; i < edges.Count; i++)
            {
                var (weight, neighbor) = edges.Get(i);
                var next = vertices.IndexOf(neighbor);

                if (!settled[next])
                {
                    OfferDistance<TWeight, TFrontier>(frontier, next, distance + weight);
                }
            }
        }

        return distances;
    }

    // An unsettled vertex enters the frontier at the candidate distance, or is lowered to it when the candidate
    // beats its best known one.
    private static void OfferDistance<TWeight, TFrontier>(TFrontier frontier, int vertex, TWeight candidate)
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IIndexedPriorityQueue<int, TWeight, MinHeapOrder<TWeight>>
    {
        if (!frontier.Contains(vertex))
        {
            frontier.Push(vertex, candidate);
        }
        else if (candidate < frontier.PriorityOf(vertex))
        {
            frontier.Update(vertex, candidate);
        }
    }
}
