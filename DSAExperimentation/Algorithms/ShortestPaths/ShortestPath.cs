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
// without a frontier argument hand it the binary Heap; the overloads taking one compose a d-ary
// heap or any other witness in (the review's heap discussion: a wider heap trades more
// comparisons per sift-down for fewer levels, which is the tradeoff a decrease-key-free Dijkstra,
// pushing once per relaxation, is the textbook case for).
//
// The two state axes compose over both shapes: every search can fill a caller's predecessor
// map, take a caller-chosen frontier, or both through FrontierAndPredecessors, and Path walks
// a recorded map back into the path it encodes. The overload files split by shape - the
// topology-shaped ones here beside the weighted instance's in the sibling .Weighted files, and
// the Dijkstra and A* families apart - each delegating to this one Explore.
/// <summary>
/// Single-source shortest paths over non-negative edge weights, by Dijkstra's algorithm or by A* toward one target.
/// </summary>
public static partial class ShortestPath
{
    private const string FrontierNotEmptyMessage = "The frontier must start empty.";
    private const string NoPredecessorChainMessage = "The predecessor map holds no chain from the target back to the source.";

    /// <summary>
    /// Walks a predecessor map back from a target to its source, recovering the path a search recorded.
    /// </summary>
    /// <typeparam name="TNode">The node type, which is also the map's key.</typeparam>
    /// <param name="predecessors">
    /// The map a search filled: each reached node's predecessor. The source has no entry.
    /// </param>
    /// <param name="source">The node the path starts at.</param>
    /// <param name="target">The node the path ends at.</param>
    /// <returns>
    /// The path's nodes from <paramref name="source"/> to <paramref name="target"/> inclusive - the single
    /// source when they are the same node.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="predecessors"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// The map holds no chain from <paramref name="target"/> back to <paramref name="source"/> - an
    /// unreachable target, or a map filled by a search that did not reach it.
    /// </exception>
    public static IReadOnlyList<TNode> Path<TNode>(
        Dictionary<TNode, TNode> predecessors, TNode source, TNode target)
        where TNode : class
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        var path = new List<TNode> { target };
        var node = target;

        while (!node.Equals(source))
        {
            if (!predecessors.TryGetValue(node, out var predecessor))
            {
                throw new ArgumentException(NoPredecessorChainMessage, nameof(predecessors));
            }

            path.Add(predecessor);
            node = predecessor;
        }

        path.Reverse();
        return path;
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
