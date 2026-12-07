using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;


namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Dijkstra and A* are the same priority-queue relaxation loop; the only things that
// vary between them are what a candidate's queue priority is (real distance alone,
// vs real distance plus a heuristic estimate of what's left) and whether there's a
// specific target to stop early at. Both are expressed here as a search goal (TGoal,
// ShortestPath.Goals.cs) on one shared Explore core, rather than as two parallel
// implementations: Dijkstra's goal is exhaustive, A*'s is one target under a
// consistent heuristic - see IPathHeuristic for why that's sound (A* under
// ZeroHeuristic settles vertices in exactly Dijkstra's order).
//
// Requires every edge weight to be non-negative. Neither Dijkstra nor AStar is correct
// otherwise - a settled node could still have a cheaper path through an edge this
// hasn't relaxed yet - and nothing here checks it; it's on the caller's TEdges.
//
// Path sums must also fit TWeight: a relaxation adds with the type's own operator, unchecked, so an
// integer sum past TWeight.MaxValue wraps negative and reads as a shorter path than every real one
// (ShortestPathNumericLimitTests pins it); a floating sum past the maximum becomes infinity, which
// still orders after every finite distance. Choosing a checked or saturating arithmetic is the
// numeric-realization objective's, not this loop's.
//
// The adjacency arrives as a TWeighted value, the instance shape of IEdgeTopology, so
// a weighted topology that carries its context can reach the same body; the static
// overloads hand the engines default(StaticWeightedSuccessors<...>). The weighted
// overloads take any notnull vertex - a value vertex, an int index - since "no target"
// is a goal type rather than a null vertex; the static-topology overloads keep
// TNode : class, which their topology contract states.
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
        where TNode : notnull
    {
        ArgumentNullException.ThrowIfNull(predecessors);

        var path = new List<TNode> { target };
        var node = target;

        while (!EqualityComparer<TNode>.Default.Equals(node, source))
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

    // The search's three pieces of per-vertex state are property maps (TDistances, TSettled,
    // TPredecessors): the overloads here keep distances and the settled set hashed. Distances are read
    // back, so they are retained storage; predecessors are only written, so they need only a sink, and a
    // search that records no path passes a DiscardingVertexSink - whether to record is the type's
    // decision at compile time, not a null check at every relaxation.
    private static Dictionary<TVertex, TWeight> Explore<TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier>(
        TWeighted weighted, TVertex source, TGoal goal, TFrontier frontier)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TGoal : struct, ISearchGoal<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
        => Explore<
            TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier,
            HashVertexMap<TVertex, TWeight>, HashVertexSet<TVertex>, DiscardingVertexSink<TVertex, TVertex>>(
            weighted, source, goal, frontier, new SearchMaps<HashVertexMap<TVertex, TWeight>, HashVertexSet<TVertex>, DiscardingVertexSink<TVertex, TVertex>>(new(), new(), default))
            .Values;

    private static Dictionary<TVertex, TWeight> Explore<TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier>(
        TWeighted weighted, TVertex source, TGoal goal, TFrontier frontier, Dictionary<TVertex, TVertex> predecessors)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TGoal : struct, ISearchGoal<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
        => Explore<
            TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier,
            HashVertexMap<TVertex, TWeight>, HashVertexSet<TVertex>, HashVertexMap<TVertex, TVertex>>(
            weighted, source, goal, frontier, new SearchMaps<HashVertexMap<TVertex, TWeight>, HashVertexSet<TVertex>, HashVertexMap<TVertex, TVertex>>(new(), new(), new(predecessors)))
            .Values;

    private static TDistances Explore<TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier, TDistances, TSettled, TPredecessors>(
        TWeighted weighted, TVertex source, TGoal goal, TFrontier frontier,
        SearchMaps<TDistances, TSettled, TPredecessors> maps)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TGoal : struct, ISearchGoal<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
        where TDistances : struct, IVertexMap<TVertex, TWeight>
        where TSettled : struct, IVertexSet<TVertex>
        where TPredecessors : struct, IVertexSink<TVertex, TVertex>
    {
        maps.Distances.Set(source, TWeight.Zero);
        frontier.Push((source, goal.Priority(source, TWeight.Zero)));

        while (frontier.TryPop(out var entry))
        {
            var node = entry.Node;

            // A node can be pushed more than once (once per relaxation, since the
            // priority-queue contract has no decrease-key); the first pop is always the true shortest distance, so
            // later stale entries just get skipped.
            if (!maps.Settled.Add(node))
            {
                continue;
            }

            if (goal.IsReached(node))
            {
                break;
            }

            // Every vertex pushed has a distance, so a settled one always answers here.
            if (maps.Distances.TryGetValue(node, out var distance))
            {
                RelaxNeighbors<TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier, TDistances, TSettled, TPredecessors>(
                    weighted, node, distance, goal, frontier, maps);
            }
        }

        return maps.Distances;
    }

    private static void RelaxNeighbors<TWeighted, TVertex, TEdges, TWeight, TGoal, TFrontier, TDistances, TSettled, TPredecessors>(
        TWeighted weighted, TVertex node, TWeight distance, TGoal goal, TFrontier frontier,
        SearchMaps<TDistances, TSettled, TPredecessors> maps)
        where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TWeight>
        where TVertex : notnull
        where TEdges : struct, IEdges<TVertex, TWeight>
        where TWeight : INumber<TWeight>, IMinMaxValue<TWeight>
        where TGoal : struct, ISearchGoal<TVertex, TWeight>
        where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>
        where TDistances : struct, IVertexMap<TVertex, TWeight>
        where TSettled : struct, IVertexSet<TVertex>
        where TPredecessors : struct, IVertexSink<TVertex, TVertex>
    {
        var edges = weighted.Successors(node);

        for (var i = 0; i < edges.Count; i++)
        {
            var (weight, neighbor) = edges.Get(i);
            var candidate = distance + weight;

            if (!maps.Distances.TryGetValue(neighbor, out var known) || candidate < known)
            {
                maps.Distances.Set(neighbor, candidate);
                maps.Predecessors.Set(neighbor, node);

                frontier.Push((neighbor, goal.Priority(neighbor, candidate)));
            }
        }
    }

    // Bundles the search's three property maps so a relaxation step names one state parameter; a
    // readonly struct of three structs over shared storage, so passing it by value copies references.
    private readonly record struct SearchMaps<TDistances, TSettled, TPredecessors>(
        TDistances Distances, TSettled Settled, TPredecessors Predecessors);
}
