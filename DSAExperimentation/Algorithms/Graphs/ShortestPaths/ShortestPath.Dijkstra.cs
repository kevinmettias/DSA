using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// The topology-shaped Dijkstra overloads (ARCHITECTURE §13.1): the family's single engine, entered with
// the exhaustive goal (no target, priority the distance alone) over a static edge topology, with the optional frontier and
// predecessor map the shape can carry. The weighted-instance shape is in the sibling file, and the
// engine itself - Explore, Traverse, RelaxNeighbors and the search state - in ShortestPath.cs.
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
            ExhaustiveGoal<TNode, TWeight>, Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, default, new());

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
            ExhaustiveGoal<TNode, TWeight>, Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, default, new(), predecessors);
    }

    /// <summary>
    /// Finds the shortest distance from the source to every node it reaches, drawing candidates from a
    /// caller-chosen priority queue.
    /// </summary>
    /// <param name="source">The node every distance is measured from.</param>
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (node, distance) pairs and drains lowest
    /// distance first; any witness of the contract gives the same distances.
    /// </param>
    /// <returns>
    /// Each node reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static Dictionary<TNode, TWeight> Dijkstra<TNode, TTopology, TEdges, TWeight, TFrontier>(
        TNode source, TFrontier frontier)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        return Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight,
            ExhaustiveGoal<TNode, TWeight>, TFrontier>(default, source, default, frontier);
    }

    /// <summary>
    /// Finds the shortest distance from the source to every node it reaches, drawing candidates from a
    /// caller-chosen priority queue and recording each node's predecessor.
    /// </summary>
    /// <param name="source">The node every distance is measured from.</param>
    /// <param name="search">
    /// The frontier store and the predecessor map: an empty queue draining lowest distance first, and a map
    /// the search fills with each reached node's predecessor, written rather than cleared.
    /// </param>
    /// <returns>
    /// Each node reachable from <paramref name="source"/>, the source itself at zero, mapped to its shortest
    /// distance.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="search"/> or its predecessor map is null.</exception>
    /// <exception cref="ArgumentException">The search's frontier already holds candidates.</exception>
    public static Dictionary<TNode, TWeight> Dijkstra<TNode, TTopology, TEdges, TWeight, TFrontier>(
        TNode source, FrontierAndPredecessors<TNode, TWeight, TFrontier> search)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TFrontier : class, IPriorityQueue<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>
    {
        ArgumentNullException.ThrowIfNull(search);

        if (search.Frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(search));
        }

        return Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight,
            ExhaustiveGoal<TNode, TWeight>, TFrontier>(
            default, source, default, search.Frontier, search.Predecessors);
    }
}
