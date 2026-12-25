using System.Numerics;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// The weighted-instance-shaped Dijkstra overloads (ARCHITECTURE §13.1): the family's single engine,
// entered with the exhaustive goal (no target, priority the distance alone) over a weighted-successor value carrying its own
// context, with the optional frontier and predecessor map the shape can carry. The topology shape is
// in the sibling file, and the engine itself is in ShortestPath.cs.
public static partial class ShortestPath
{


    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches, given the weighted successor value.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    public static Dictionary<TVertex, TWeight> Dijkstra<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertex source)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        => Explore<
            TWeighted, TVertex, TEdges, TWeight, ExhaustiveGoal<TVertex, TWeight>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, default, new());

    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches, recording each vertex's
    /// predecessor on the shortest path.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="predecessors">
    /// The map the search fills: each reached vertex's predecessor, the vertex it was last relaxed from.
    /// The source has none, and the map is written rather than cleared.
    /// </param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    public static Dictionary<TVertex, TWeight> Dijkstra<TWeighted, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertex source, Dictionary<TVertex, TVertex> predecessors)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        return Explore<
            TWeighted, TVertex, TEdges, TWeight, ExhaustiveGoal<TVertex, TWeight>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, default, new(), predecessors);
    }

    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches, drawing candidates from a
    /// caller-chosen priority queue.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (vertex, distance) pairs and drains lowest
    /// distance first; any witness of the contract gives the same distances.
    /// </param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static Dictionary<TVertex, TWeight> Dijkstra<TWeighted, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertex source, TFrontier frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.FrontierNotEmptyMessage, nameof(frontier));
        }

        return Explore<TWeighted, TVertex, TEdges, TWeight, ExhaustiveGoal<TVertex, TWeight>, TFrontier>(
            weighted, source, default, frontier);
    }

    // Only sound when THeuristic is consistent (see IPathHeuristic) - that's exactly
    // what guarantees a node's first pop already carries its true shortest distance,
    // which is what lets Explore stop as soon as target is settled, instead of
    // exhausting the whole graph the way Dijkstra does.

    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches, drawing candidates from
    /// a caller-chosen priority queue and recording each vertex's predecessor.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="search">
    /// The frontier store and the predecessor map: an empty queue draining lowest distance first, and a map
    /// the search fills with each reached vertex's predecessor, written rather than cleared.
    /// </param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="search"/> or its predecessor map is null.</exception>
    /// <exception cref="ArgumentException">The search's frontier already holds candidates.</exception>
    public static Dictionary<TVertex, TWeight> Dijkstra<TWeighted, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertex source, FrontierAndPredecessors<TVertex, TWeight, TFrontier> search)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        ArgumentNullException.ThrowIfNull(search);

        if (search.Frontier.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.FrontierNotEmptyMessage, nameof(search));
        }

        return Explore<TWeighted, TVertex, TEdges, TWeight, ExhaustiveGoal<TVertex, TWeight>, TFrontier>(
            weighted, source, default, search.Frontier, search.Predecessors);
    }

    // The workspace form (round 8, H3; the ledger's G5, option (a)): every piece of the search's state is
    // the caller's - the frontier, and the distances, settled set and predecessors as property maps - so a
    // caller running many searches over one graph allocates them once, and a stamped map and set reset
    // in O(1) between runs. The lifecycle is ARCHITECTURE.md's workspace rule: the frontier and the maps
    // start empty; the distances and predecessors hold the answer until the caller clears them; after a
    // search that throws, every piece is unspecified until cleared. The overloads above are the
    // convenience surface over the same Explore.
    /// <summary>
    /// Fills caller-supplied property maps with the shortest distance from the source to every vertex it reaches
    /// and each reached vertex's predecessor, drawing candidates from a caller-supplied priority queue; correct
    /// only when no edge weight is negative.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <param name="frontier">An empty priority queue draining lowest priority first, which the search fills and empties.</param>
    /// <param name="distances">
    /// A map with no value set, which the search fills: each vertex reachable from <paramref name="source"/>, the
    /// source itself at zero, gets its shortest distance, and an unreached vertex stays unset.
    /// </param>
    /// <param name="settled">An empty set, which the search fills with every vertex whose distance it settles.</param>
    /// <param name="predecessors">
    /// Receives each reached vertex's predecessor on a shortest path, the source excepted; a
    /// <see cref="DiscardingVertexSink{TVertex, TValue}"/> when no path is wanted.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="frontier"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static void Dijkstra<TWeighted, TVertex, TEdges, TWeight, TFrontier, TDistances, TSettled, TPredecessors>(
        TWeighted weighted, TVertex source, TFrontier frontier, TDistances distances, TSettled settled, TPredecessors predecessors)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
        where TDistances : struct, IVertexMap<TVertex, TWeight>
        where TSettled : struct, IVertexSet<TVertex>
        where TPredecessors : struct, IVertexSink<TVertex, TVertex>
    {
        ArgumentNullException.ThrowIfNull(frontier);

        if (frontier.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.FrontierNotEmptyMessage, nameof(frontier));
        }

        _ = Explore<TWeighted, TVertex, TEdges, TWeight, ExhaustiveGoal<TVertex, TWeight>, TFrontier, TDistances, TSettled, TPredecessors>(
            weighted, source, default, frontier, new SearchMaps<TDistances, TSettled, TPredecessors>(distances, settled, predecessors));
    }

    // Over a dense universe the search's distances and settled set are a DenseVertexMap and a
    // DenseVertexSet - one array slot per vertex and no hash - and no predecessors are kept. The
    // vertex is any notnull type, so an int-indexed graph runs with no boxing and no dictionary.
    /// <summary>
    /// Finds the shortest distance from the source to every vertex it reaches, keeping the search's state in
    /// arrays indexed by a dense universe, correct only when no edge weight is negative.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The universe that numbers every vertex the search can reach.</param>
    /// <param name="source">The vertex every distance is measured from.</param>
    /// <returns>
    /// A map giving each vertex reachable from <paramref name="source"/>, the source itself at zero, its shortest
    /// distance; a vertex the source does not reach has no value.
    /// </returns>
    public static DenseVertexMap<TVertex, TWeight, TVertices> Dijkstra<TWeighted, TVertices, TVertex, TEdges, TWeight>(
        TWeighted weighted, TVertices vertices, TVertex source)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        => Explore<
            TWeighted, TVertex, TEdges, TWeight, ExhaustiveGoal<TVertex, TWeight>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>,
            DenseVertexMap<TVertex, TWeight, TVertices>, DenseVertexSet<TVertex, TVertices>, DiscardingVertexSink<TVertex, TVertex>>(
            weighted, source, default, new(),
            new SearchMaps<DenseVertexMap<TVertex, TWeight, TVertices>, DenseVertexSet<TVertex, TVertices>, DiscardingVertexSink<TVertex, TVertex>>(
                new(vertices), new(vertices), default));
}
