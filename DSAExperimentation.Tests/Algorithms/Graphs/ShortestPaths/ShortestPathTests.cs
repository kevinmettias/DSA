using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Grids;
using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

public sealed partial class ShortestPathTests
{
    [Fact]
    public void Dijkstra_ComputesCorrectDistancesFromSource()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();

        var distances = ShortestPath.Dijkstra<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(a);

        Assert.Equal(0, distances[a]);
        Assert.Equal(1, distances[b]);
        Assert.Equal(3, distances[c]); // A-B-C = 1+2, cheaper than direct A-C = 4
        Assert.Equal(4, distances[d]); // A-B-C-D = 1+2+1, cheaper than A-C-D = 5 or A-B-D = 6
    }

    [Fact]
    public void Dijkstra_UnreachableNode_IsAbsentFromResult()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();
        var unreachable = new WeightedNode("Z");

        var distances = ShortestPath.Dijkstra<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(a);

        Assert.False(distances.ContainsKey(unreachable));
    }

    [Fact]
    public void AStar_WithZeroHeuristic_AgreesWithDijkstra()
    {
        // ZeroHeuristic makes every candidate's priority equal its real accumulated
        // distance, same as Dijkstra's - proof AStar isn't a parallel
        // implementation, it's the same Explore core under a different THeuristic.
        var (a, _, _, d) = WeightedGraphs.SampleGraph();

        var distance = ShortestPath.AStar<
            WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int, ZeroHeuristic<WeightedNode, int>>(
            a, d);

        Assert.Equal(4, distance);
    }

    [Fact]
    public void AStar_RoutesAroundAWall_MatchingDijkstrasDistance()
    {
        var nodes = WeightedGrids.WithCenterWall();
        var start = nodes[(1, 0)];
        var target = nodes[(1, 2)];

        var aStarDistance = ShortestPath.AStar<
            WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int, ManhattanHeuristic>(
            start, target);

        var dijkstraDistances = ShortestPath.Dijkstra<
            WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int>(start);

        // The wall makes the true distance (4) longer than the heuristic's
        // unobstructed straight-line estimate (2) - AStar still has to find the real
        // detour, not just report the heuristic.
        Assert.Equal(4, aStarDistance);
        Assert.Equal(dijkstraDistances[target], aStarDistance);
    }

    [Fact]
    public void AStar_UnreachableTarget_ReturnsNull()
    {
        var nodes = WeightedGrids.WithCenterWall();
        var start = nodes[(0, 0)];
        var unreachable = new WeightedGridNode(99, 99);

        var distance = ShortestPath.AStar<
            WeightedGridNode, WeightedGridTopology, ListEdges<WeightedGridNode, int>, int, ManhattanHeuristic>(
            start, unreachable);

        Assert.Null(distance);
    }

    [Fact]
    public void EdgeTopologyAsGraphTopology_LetsWeightedTopologyBeUsedByPlainGraphReduce()
    {
        // Same graph, weights discarded entirely via the generic projection - no
        // hand-written wrapper, and proves it genuinely composes with the
        // pre-existing, weight-agnostic algorithms rather than needing its own
        // parallel implementation.
        var (a, _, _, _) = WeightedGraphs.SampleGraph();

        var count = Reduce.Graph<
            WeightedNode,
            EdgeTopologyAsGraphTopology<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>,
            EdgeTargets<WeightedNode, int, ListEdges<WeightedNode, int>>,
            BreadthFirstReduceOrder<WeightedNode>,
            CountWeightedNodesReduceAlgebra,
            int>(a);

        Assert.Equal(4, count);
    }

    [Fact]
    public void Dijkstra_InstanceOverload_AnswersWhatTheStaticOverloadAnswers()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();

        var instance = ShortestPath.Dijkstra<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int>(default, a);
        var expected = ShortestPath.Dijkstra<
            WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(a);

        Assert.Equal(expected, instance);
    }

    [Fact]
    public void AStar_InstanceOverload_AnswersWhatTheStaticOverloadAnswers()
    {
        var (a, _, _, d) = WeightedGraphs.SampleGraph();

        var distance = ShortestPath.AStar<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int, ZeroHeuristic<WeightedNode, int>>(default, a, d);

        Assert.Equal(4, distance);
    }

    [Fact]
    public void AStar_InstanceUnreachableTarget_ReturnsNull()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();

        var distance = ShortestPath.AStar<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int, ZeroHeuristic<WeightedNode, int>>(
            default, a, new WeightedNode("Z"));

        Assert.Null(distance);
    }

    // The state component the exploration matrix names beside distance: the predecessor each vertex was
    // last relaxed from, walked back to recover the path the distances only measure.
    [Fact]
    public void Dijkstra_WithPredecessors_RecordsTheShortestPath()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distances = ShortestPath.Dijkstra<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int>(default, a, predecessors);

        Assert.Equal(4, distances[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(a, predecessors[b]);
        Assert.False(predecessors.ContainsKey(a));
    }

    [Fact]
    public void AStar_WithPredecessors_RecordsThePathToTheTarget()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distance = ShortestPath.AStar<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int, ZeroHeuristic<WeightedNode, int>>(
            default, a, d, predecessors);

        Assert.Equal(4, distance);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(a, predecessors[b]);
    }

    // The topology-shaped overloads mirror the weighted ones: the same map, through the static
    // weighted-successor adapter.
    [Fact]
    public void Dijkstra_StaticOverload_WithPredecessors_RecordsThePath()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distances = ShortestPath.Dijkstra<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            a, predecessors);

        Assert.Equal(4, distances[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(a, predecessors[b]);
    }

    [Fact]
    public void AStar_StaticOverload_WithPredecessors_RecordsThePathToTheTarget()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        var distance = ShortestPath.AStar<
            WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int, ZeroHeuristic<WeightedNode, int>>(
            a, d, predecessors);

        Assert.Equal(4, distance);
        Assert.Equal(c, predecessors[d]);
        Assert.Equal(b, predecessors[c]);
        Assert.Equal(a, predecessors[b]);
    }

    // The predecessor map consumable: the search records, this walks the chain back into the path.
    [Fact]
    public void Path_WalksTheRecordedChainFromSourceToTarget()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        ShortestPath.Dijkstra<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int>(default, a, predecessors);

        Assert.Equal([a, b, c, d], ShortestPath.Path(predecessors, a, d));
    }

    [Fact]
    public void Path_FromTheSourceToItself_IsTheSourceAlone()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();

        Assert.Equal([a], ShortestPath.Path(new Dictionary<WeightedNode, WeightedNode>(), a, a));
    }

    [Fact]
    public void Path_AChainTheMapDoesNotHold_Throws()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        Assert.Throws<ArgumentException>(
            () => ShortestPath.Path(predecessors, a, new WeightedNode("Z")));
    }

    [Fact]
    public void Path_ANullMap_IsRefused()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();

#pragma warning disable CS8625 // the null is the argument under test: the method must refuse it.
        Assert.Throws<ArgumentNullException>(() => ShortestPath.Path<WeightedNode>(predecessors: null, a, a));
#pragma warning restore CS8625
    }

    [Fact]
    public void Dijkstra_WithPredecessors_LeavesUnreachableVerticesAbsent()
    {
        var (a, _, _, _) = WeightedGraphs.SampleGraph();
        var predecessors = new Dictionary<WeightedNode, WeightedNode>();

        ShortestPath.Dijkstra<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            WeightedNode, ListEdges<WeightedNode, int>, int>(default, a, predecessors);

        Assert.False(predecessors.ContainsKey(new WeightedNode("Z")));
    }

    [Fact]
    public void Predecessors_ANullMap_IsRefused()
    {
        var (a, _, _, d) = WeightedGraphs.SampleGraph();

#pragma warning disable CS8625 // the null is the argument under test: the overload must refuse it.
        Assert.Throws<ArgumentNullException>(() =>
            ShortestPath.Dijkstra<
                StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
                WeightedNode, ListEdges<WeightedNode, int>, int>(default, a, predecessors: null));
        Assert.Throws<ArgumentNullException>(() =>
            ShortestPath.AStar<
                StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
                WeightedNode, ListEdges<WeightedNode, int>, int, ZeroHeuristic<WeightedNode, int>>(
                default, a, d, predecessors: null));
#pragma warning restore CS8625
    }
}
