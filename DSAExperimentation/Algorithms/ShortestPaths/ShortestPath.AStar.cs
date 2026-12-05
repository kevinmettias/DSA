using System.Numerics;

using DSAExperimentation.DataStructures.Heap;
using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.ShortestPaths;

namespace DSAExperimentation.Algorithms.ShortestPaths;

// The A*-shaped overloads (ARCHITECTURE §13.1): the same engine with a caller's consistent heuristic and
// an optional target to stop at, in the topology and weighted-instance shapes, with the optional frontier
// and predecessor map each shape can carry. The engine itself is in ShortestPath.cs.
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
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight, THeuristic,
            Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, target, new());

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
            StaticWeightedSuccessors<TTopology, TNode, TEdges, TWeight>, TNode, TEdges, TWeight, THeuristic,
            Heap<(TNode Node, TWeight Priority), ByPriorityOrder<TNode, TWeight>>>(
            default, source, target, new(), predecessors);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, given the weighted successor value.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at; the search stops once its distance is settled.</param>
    /// <returns>
    /// The shortest distance, zero when the two vertices are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    public static TWeight? AStar<TWeighted, TVertex, TEdges, TWeight, THeuristic>(
        TWeighted weighted, TVertex source, TVertex target)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
    {
        var distances = Explore<
            TWeighted, TVertex, TEdges, TWeight, THeuristic,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, target, new());

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, recording each vertex's
    /// predecessor on the shortest path.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at; the search stops once its distance is settled.</param>
    /// <param name="predecessors">
    /// The map the search fills: each reached vertex's predecessor, the vertex it was last relaxed from. The path
    /// from <paramref name="target"/> back to <paramref name="source"/> is complete when a distance is
    /// returned; other vertices the search did not reach before settling the target are absent. The map is
    /// written rather than cleared.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two vertices are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    public static TWeight? AStar<TWeighted, TVertex, TEdges, TWeight, THeuristic>(
        TWeighted weighted, TVertex source, TVertex target, Dictionary<TVertex, TVertex> predecessors)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        var distances = Explore<
            TWeighted, TVertex, TEdges, TWeight, THeuristic,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, target, new(), predecessors);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, drawing candidates from a
    /// caller-chosen priority queue.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at; the search stops once its distance is settled.</param>
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (vertex, priority) pairs and drains lowest
    /// priority first; any witness of the contract gives the same distance.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two vertices are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static TWeight? AStar<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
        TWeighted weighted, TVertex source, TVertex target, TFrontier frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        var distances = Explore<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
            weighted, source, target, frontier);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, drawing candidates from a
    /// caller-chosen priority queue and recording each vertex's predecessor.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at; the search stops once its distance is settled.</param>
    /// <param name="frontier">
    /// An empty priority queue the search fills with candidate (vertex, priority) pairs and drains lowest
    /// priority first; any witness of the contract gives the same distance.
    /// </param>
    /// <param name="predecessors">
    /// The map the search fills: each vertex it relaxed from, the vertex it was last relaxed from. The path
    /// from <paramref name="target"/> back to <paramref name="source"/> is complete when a distance is
    /// returned. The map is written rather than cleared.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two vertices are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="frontier"/> already holds candidates.</exception>
    public static TWeight? AStar<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
        TWeighted weighted, TVertex source, TVertex target, TFrontier frontier,
        Dictionary<TVertex, TVertex> predecessors)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        var distances = Explore<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
            weighted, source, target, frontier, predecessors);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }
}
