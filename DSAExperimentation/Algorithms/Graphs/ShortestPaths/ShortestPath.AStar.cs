using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// The topology-shaped A* overloads (ARCHITECTURE §13.1): the same engine with a caller's consistent
// heuristic and a target to stop at, over a static edge topology, with the optional frontier
// and predecessor map the shape can carry. The weighted-instance shape is in the sibling file, and the
// engine itself is in ShortestPath.cs.
public static partial class ShortestPath
{


    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, which needs a consistent
    /// <c>THeuristic</c> and no negative edge weight.
    /// </summary>
    /// <param name="source">The node the path starts at.</param>
    /// <param name="target">The node the path ends at; the search stops once its distance is settled.</param>
    /// <returns>
    /// The shortest distance, zero when the two nodes are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    public static TWeight? AStar<TNode, TTopology, TEdges, TWeight, THeuristic>(TNode source, TNode target)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TNode, TWeight>
    {
        var distances = Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight, TargetGoal<TNode, TWeight, THeuristic>,
            Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, new TargetGoal<TNode, TWeight, THeuristic>(target), new());

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, recording each node's
    /// predecessor on the shortest path.
    /// </summary>
    /// <param name="source">The node the path starts at.</param>
    /// <param name="target">The node the path ends at; the search stops once its distance is settled.</param>
    /// <param name="predecessors">
    /// The map the search fills: each reached node's predecessor, the node it was last relaxed from. The path
    /// from <paramref name="target"/> back to <paramref name="source"/> is complete when a distance is
    /// returned; other nodes the search did not reach before settling the target are absent. The map is
    /// written rather than cleared.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two nodes are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    public static TWeight? AStar<TNode, TTopology, TEdges, TWeight, THeuristic>(
        TNode source, TNode target, Dictionary<TNode, TNode> predecessors)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TNode, TWeight>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        var distances = Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight, TargetGoal<TNode, TWeight, THeuristic>,
            Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, new TargetGoal<TNode, TWeight, THeuristic>(target), new(), predecessors);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, drawing candidates from a
    /// caller-chosen priority queue.
    /// </summary>
    /// <param name="source">The node the path starts at.</param>
    /// <param name="target">The node the path ends at; the search stops once its distance is settled.</param>
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (node, priority) pairs and drains lowest
    /// priority first; any witness of the contract gives the same distance.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two nodes are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static TWeight? AStar<TNode, TTopology, TEdges, TWeight, THeuristic, TFrontier>(
        TNode source, TNode target, TFrontier frontier)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TNode, TWeight>
        where TFrontier : class, IPriorityQueue<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        var distances = Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight, TargetGoal<TNode, TWeight, THeuristic>,
            TFrontier>(default, source, new TargetGoal<TNode, TWeight, THeuristic>(target), frontier);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, drawing candidates from a
    /// caller-chosen priority queue and recording each node's predecessor.
    /// </summary>
    /// <param name="source">The node the path starts at.</param>
    /// <param name="target">The node the path ends at; the search stops once its distance is settled.</param>
    /// <param name="search">
    /// The frontier store and the predecessor map: an empty queue draining lowest priority first, and a map
    /// the search fills with each relaxed node's predecessor. The path from <paramref name="target"/> back
    /// to <paramref name="source"/> is complete when a distance is returned.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two nodes are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="search"/> or its predecessor map is null.</exception>
    /// <exception cref="ArgumentException">The search's frontier already holds candidates.</exception>
    public static TWeight? AStar<TNode, TTopology, TEdges, TWeight, THeuristic, TFrontier>(
        TNode source, TNode target, FrontierAndPredecessors<TNode, TWeight, TFrontier> search)
        where TNode : class
        where TTopology : struct, IEdgeTopology<TNode, TEdges, TWeight>
        where TEdges : struct, IEdges<TNode, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TNode, TWeight>
        where TFrontier : class, IPriorityQueue<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>
    {
        ArgumentNullException.ThrowIfNull(search);

        if (search.Frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(search));
        }

        var distances = Explore<
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight, TargetGoal<TNode, TWeight, THeuristic>,
            TFrontier>(default, source, new TargetGoal<TNode, TWeight, THeuristic>(target), search.Frontier, search.Predecessors);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }
}
