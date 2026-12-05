using System.Numerics;

using DSAExperimentation.DataStructures.Heap;
using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graph.ShortestPaths;

namespace DSAExperimentation.Algorithms.ShortestPaths;

// Dijkstra and A* are the same priority-queue relaxation loop; the only things that
// vary between them are what a candidate's queue priority is (real distance alone,
// vs real distance plus a heuristic estimate of what's left) and whether there's a
// specific target to stop early at. Both are expressed here as THeuristic plus an
// optional target on one shared Explore core, rather than as two parallel
// implementations - see IPathHeuristic for why that's sound (ZeroHeuristic
// degenerates to exactly Dijkstra's behavior).
//
// Requires every edge weight to be non-negative. Neither Dijkstra nor AStar is correct
// otherwise - a settled node could still have a cheaper path through an edge this
// hasn't relaxed yet - and nothing here checks it; it's on the caller's TEdges.
//
// The adjacency arrives as a TWeighted value, the instance shape of IEdgeTopology, so
// a weighted topology that carries its context can reach the same body; the static
// overloads hand the engines default(StaticWeightedSuccessors<...>). AStar and Dijkstra
// keep TNode : class because IPathHeuristic states it, and widening that contract is
// not this pass's to make.
//
// TWeight uses .NET's generic math (INumber/IMinMaxValue) for +, <, Zero - the same
// static-abstract-member dispatch used everywhere else in this library, just from
// the BCL instead of a hand-rolled interface. The frontier is any IPriorityQueue ordered by
// ByPriorityOrder, so only .Priority is ever compared: the relaxation loop asks the abstract
// type for "the lowest-priority candidate" and never learns which store answers. The overloads
// without a frontier argument hand it the binary Heap; the frontier overload is where a d-ary
// heap or any other witness of the contract is composed in (the review's heap discussion:
// a wider heap trades more comparisons per sift-down for fewer levels, which is the tradeoff a
// decrease-key-free Dijkstra, pushing once per relaxation, is the textbook case for).
/// <summary>
/// Single-source shortest paths over non-negative edge weights, by Dijkstra's algorithm or by A* toward one target.
/// </summary>
public static class ShortestPath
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
            throw new ArgumentException("The frontier must start empty.", nameof(frontier));
        }

        return Explore<TWeighted, TVertex, TEdges, TWeight, ZeroHeuristic<TVertex, TWeight>, TFrontier>(
            weighted, source, target: null, frontier);
    }

    // Only sound when THeuristic is consistent (see IPathHeuristic) - that's exactly
    // what guarantees a node's first pop already carries its true shortest distance,
    // which is what lets Explore stop as soon as target is settled, instead of
    // exhausting the whole graph the way Dijkstra does.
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
    /// The map the search fills: each node it relaxed from, the node it was last relaxed from. The path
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
    /// The map the search fills: each vertex it relaxed from, the vertex it was last relaxed from. The path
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
            throw new ArgumentException("The frontier must start empty.", nameof(frontier));
        }

        var distances = Explore<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
            weighted, source, target, frontier);

        return distances.TryGetValue(target, out var distance) ? distance : null;
    }

    private static Dictionary<TVertex, TWeight> Explore<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
        TWeighted weighted, TVertex source, TVertex? target, TFrontier frontier,
        Dictionary<TVertex, TVertex>? predecessors = null)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        var state = new SearchState<TVertex, TWeight, TFrontier>(frontier, predecessors);
        state.Distances[source] = TWeight.Zero;
        var initialPriority = THeuristic.Estimate(source, target);
        state.Queue.Push((source, initialPriority));
        Traverse<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(weighted, state, target);

        return state.Distances;
    }

    private static void Traverse<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
        TWeighted weighted, SearchState<TVertex, TWeight, TFrontier> state, TVertex? target)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        while (state.Queue.TryPop(out var entry))
        {
            var node = entry.Node;

            // A node can be pushed more than once (once per relaxation, since the
            // priority-queue contract has no decrease-key); the first pop is always the true shortest distance, so
            // later stale entries just get skipped.
            if (!state.Settled.Add(node))
            {
                continue;
            }

            if (target is not null && node.Equals(target))
            {
                break;
            }

            RelaxNeighbors<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
                weighted, node, state.Distances[node], target, state);
        }
    }

    private static void RelaxNeighbors<TWeighted, TVertex, TEdges, TWeight, THeuristic, TFrontier>(
        TWeighted weighted, TVertex node, TWeight distance, TVertex? target,
        SearchState<TVertex, TWeight, TFrontier> state)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : class
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where THeuristic : struct, IPathHeuristic<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        var edges = weighted.Successors(node);

        for (var i = 0; i < edges.Count; i++)
        {
            var (weight, neighbor) = edges.Get(i);
            var candidate = distance + weight;

            if (!state.Distances.TryGetValue(neighbor, out var known) || candidate < known)
            {
                state.Distances[neighbor] = candidate;

                if (state.Predecessors is { } predecessors)
                {
                    predecessors[neighbor] = node;
                }

                var priority = candidate + THeuristic.Estimate(neighbor, target);
                state.Queue.Push((neighbor, priority));
            }
        }
    }

    // Bundles the search's mutable collections so a relaxation step names one state
    // parameter instead of the distance map, the settled set and the frontier queue.
    private sealed record SearchState<TVertex, TWeight, TFrontier>(
        TFrontier Queue, Dictionary<TVertex, TVertex>? Predecessors)
        where TVertex : class
        where TWeight : IComparable<TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
    {
        public Dictionary<TVertex, TWeight> Distances { get; } = new();
        public HashSet<TVertex> Settled { get; } = new();
    }
}
