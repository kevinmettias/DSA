using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// The weighted-instance-shaped A* overloads (ARCHITECTURE §13.1): the same engine with a caller's
// consistent heuristic and a target to stop at, over a weighted-successor value carrying its
// own context, with the optional frontier and predecessor map the shape can carry. The topology shape
// is in the sibling file, and the engine itself is in ShortestPath.cs.
public static partial class ShortestPath
{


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
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
    {
        var distances = Explore<
            TWeighted, TVertex, TEdges, TWeight, TargetGoal<TVertex, TWeight, THeuristic>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, new TargetGoal<TVertex, TWeight, THeuristic>(target), new());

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
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        var distances = Explore<
            TWeighted, TVertex, TEdges, TWeight, TargetGoal<TVertex, TWeight, THeuristic>,
            Heap<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>>(
            weighted, source, new TargetGoal<TVertex, TWeight, THeuristic>(target), new(), predecessors);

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
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        if (frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(frontier));
        }

        var distances = Explore<TWeighted, TVertex, TEdges, TWeight, TargetGoal<TVertex, TWeight, THeuristic>, TFrontier>(
            weighted, source, new TargetGoal<TVertex, TWeight, THeuristic>(target), frontier);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    /// <summary>
    /// Finds the shortest distance from the source to the target with A*, drawing candidates from a
    /// caller-chosen priority queue and recording each vertex's predecessor.
    /// </summary>
    /// <param name="weighted">The graph's weighted adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="source">The vertex the path starts at.</param>
    /// <param name="target">The vertex the path ends at; the search stops once its distance is settled.</param>
    /// <param name="search">
    /// The frontier store and the predecessor map: an empty queue draining lowest priority first, and a map
    /// the search fills with each relaxed vertex's predecessor. The path from <paramref name="target"/> back
    /// to <paramref name="source"/> is complete when a distance is returned.
    /// </param>
    /// <returns>
    /// The shortest distance, zero when the two vertices are the same, or <c>null</c> when <paramref
    /// name="target"/> cannot be reached.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="search"/> or its predecessor map is null.</exception>
    /// <exception cref="ArgumentException">The search's frontier already holds candidates.</exception>
    public static TWeight? AStar<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
        TWeighted weighted, TVertex source, TVertex target,
        FrontierAndPredecessors<TVertex, TWeight, TFrontier> search)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : struct, INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        ArgumentNullException.ThrowIfNull(search);

        if (search.Frontier.Count != 0)
        {
            throw new ArgumentException(FrontierNotEmptyMessage, nameof(search));
        }

        var distances = Explore<TWeighted, TVertex, TEdges, TWeight, TargetGoal<TVertex, TWeight, THeuristic>, TFrontier>(
            weighted, source, new TargetGoal<TVertex, TWeight, THeuristic>(target), search.Frontier, search.Predecessors);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }
}
