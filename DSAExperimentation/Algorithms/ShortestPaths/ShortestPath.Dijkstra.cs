using System.Numerics;

using DSAExperimentation.DataStructures.Heap;
using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.ShortestPaths;

namespace DSAExperimentation.Algorithms.ShortestPaths;

// The Dijkstra-shaped overloads (ARCHITECTURE §13.1): the family's single engine, entered with the zero
// heuristic and no target, in the topology and weighted-instance shapes, with the optional frontier and
// predecessor map each shape can carry. The engine itself - Explore, Traverse, RelaxNeighbors and the
// search state - is in ShortestPath.cs; these overloads hand it their arguments and nothing else.
public static partial class ShortestPath
{
    /// <summary>
    /// Finds the shortest distance from the source to every node it reaches, correct only when no edge weight
    /// is negative.
    /// </summary>
    /// <param name="source">The node every distance is measured from.</param>
    /// <returns>
    /// Each node reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    public static Dictionary<TNode, TWeight> Dijkstra<TNode, TTopology, TEdges, TWeight>(TNode source)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        => Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight,
            ZeroHeuristic<TNode, TWeight>, Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, target: null, new());

    /// <summary>
    /// Finds the shortest distance from the source to every node it reaches, recording each node's
    /// predecessor on the shortest path.
    /// </summary>
    /// <param name="source">The node every distance is measured from.</param>
    /// <param name="predecessors">
    /// The map the search fills: each reached node's predecessor, the node it was last relaxed from. The
    /// source has none, and the map is written rather than cleared.
    /// </param>
    /// <returns>
    /// Each node reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    public static Dictionary<TNode, TWeight> Dijkstra<TNode, TTopology, TEdges, TWeight>(
        TNode source, Dictionary<TNode, TNode> predecessors)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        return Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight,
            ZeroHeuristic<TNode, TWeight>, Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, target: null, new(), predecessors);
    }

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
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        => Explore<
            TWeighted, TVertex, TEdges, TWeight, ZeroHeuristic<TVertex, TWeight>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, target: null, new());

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
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        return Explore<
            TWeighted, TVertex, TEdges, TWeight, ZeroHeuristic<TVertex, TWeight>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, target: null, new(), predecessors);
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
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        return Explore<TWeighted, TVertex, TEdges, TWeight, ZeroHeuristic<TVertex, TWeight>, TFrontier>(
            weighted, source, target: null, frontier);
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
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (vertex, distance) pairs and drains lowest
    /// distance first; any witness of the contract gives the same distances.
    /// </param>
    /// <param name="predecessors">
    /// The map the search fills: each reached vertex's predecessor, the vertex it was last relaxed from.
    /// The source has none, and the map is written rather than cleared.
    /// </param>
    /// <returns>
    /// Each vertex reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static Dictionary<TVertex, TWeight> Dijkstra<TWeighted, TVertex, TEdges, TWeight, TFrontier>(
        TWeighted weighted, TVertex source, TFrontier frontier, Dictionary<TVertex, TVertex> predecessors)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        return Explore<TWeighted, TVertex, TEdges, TWeight, ZeroHeuristic<TVertex, TWeight>, TFrontier>(
            weighted, source, target: null, frontier, predecessors);
    }
}
