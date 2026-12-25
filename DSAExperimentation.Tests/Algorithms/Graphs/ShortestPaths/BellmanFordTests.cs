using System.Numerics;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

public sealed partial class BellmanFordTests
{
    // Whether there is a negative cycle rests on exact sums (RoundedPathTests shows rounded ones reporting cycles that
    // are not there), so every form refuses a weight that rounds.
    [Fact]
    public void TryComputeDistances_InEveryForm_TakesIntegerWeightsOnly()
    {
        var weights = typeof(BellmanFord).GetMethods()
            .Where(method => method.Name == nameof(BellmanFord.TryComputeDistances))
            .Select(method => method.GetGenericArguments().Single(parameter => parameter.Name == "TWeight"))
            .ToList();

        Assert.NotEmpty(weights);
        Assert.All(weights, weight => Assert.Contains(
            weight.GetGenericParameterConstraints(),
            constraint => constraint.IsGenericType && constraint.GetGenericTypeDefinition() == typeof(IBinaryInteger<>)));
    }

    [Fact]
    public void TryComputeDistances_SampleGraph_MatchesDijkstra()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();

        var succeeded = BellmanFord.TryComputeDistances<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            [a, b, c, d], a, out var distances);

        Assert.True(succeeded);
        Assert.Equal(0, distances[a]);
        Assert.Equal(1, distances[b]);
        Assert.Equal(Fixtures.SampleExpectedDistanceToC, distances[c]);
        Assert.Equal(Fixtures.SampleExpectedDistanceToD, distances[d]);
    }

    [Fact]
    public void TryComputeDistances_UnreachableNode_IsAbsentFromResult()
    {
        var (a, b, _, _) = WeightedGraphs.SampleGraph();
        var unreachable = new WeightedNode(Fixtures.NodeZ);

        var succeeded = BellmanFord.TryComputeDistances<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            [a, b, unreachable], a, out var distances);

        Assert.True(succeeded);
        Assert.False(distances.ContainsKey(unreachable));
    }

    // A -[4]-> B -[-2]-> C makes the negative edge the whole point: the cheapest A->C is
    // 4 + -2 = 2, cheaper than skipping B entirely, so this only passes if relaxation
    // actually crosses a negative-weight edge rather than being blocked by one (the way
    // ShortestPath.Dijkstra's own non-negative-weight law would silently mis-answer here).
    [Fact]
    public void TryComputeDistances_NegativeEdgeWithoutCycle_ComputesCorrectDistances()
    {
        var a = new WeightedNode(Fixtures.NodeA);
        var b = new WeightedNode(Fixtures.NodeB);
        var c = new WeightedNode(Fixtures.NodeC);
        a.Edges.Add((Fixtures.NegativeEdgeWeightAToB, b));
        b.Edges.Add((Fixtures.NegativeEdgeWeightBToC, c));

        var succeeded = BellmanFord.TryComputeDistances<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            [a, b, c], a, out var distances);

        Assert.True(succeeded);
        Assert.Equal(0, distances[a]);
        Assert.Equal(Fixtures.NegativeEdgeExpectedDistanceToB, distances[b]);
        Assert.Equal(Fixtures.NegativeEdgeExpectedDistanceToC, distances[c]);
    }

    // A -> B enters a cycle B -> C -> B whose total weight is 1 + -3 = -2, reachable from
    // source - every extra trip around it lowers B/C's distance further, which is exactly
    // what the |V|th relaxation round is meant to catch.
    [Fact]
    public void TryComputeDistances_NegativeCycleReachableFromSource_ReturnsFalse()
    {
        var a = new WeightedNode(Fixtures.NodeA);
        var b = new WeightedNode(Fixtures.NodeB);
        var c = new WeightedNode(Fixtures.NodeC);
        a.Edges.Add((1, b));
        b.Edges.Add((1, c));
        c.Edges.Add((Fixtures.CycleWeightCToB, b));

        var succeeded = BellmanFord.TryComputeDistances<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            [a, b, c], a, out _);

        Assert.False(succeeded);
    }

    // Listed from the far end, the path's edges are relaxed last edge first, so each of the |V| - 1 rounds improves one
    // distance and only the round after them can show that nothing is left to improve.
    [Fact]
    public void TryComputeDistances_APathThatTakesEveryRound_IsNoNegativeCycle()
    {
        const int count = 8;
        var path = Enumerable.Range(0, count).Select(position => new WeightedNode($"{position}")).ToArray();

        for (var position = 0; position < count - 1; position++)
        {
            path[position].Edges.Add((-1, path[position + 1]));
        }

        var succeeded = BellmanFord.TryComputeDistances<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            path.Reverse(), path[0], out var distances);

        Assert.True(succeeded);
        Assert.Equal(1 - count, distances[path[^1]]);
    }

    // D/E's negative cycle is real, but D is omitted from `vertices`, so CollectEdges never
    // walks it and the cycle is never relaxed at all - the "can only under-report, never a
    // false positive" guarantee the doc comment states, proven directly rather than assumed.
    [Fact]
    public void TryComputeDistances_NegativeCycleOutsideGivenVertices_DoesNotFalselyReportIt()
    {
        var a = new WeightedNode(Fixtures.NodeA);
        var b = new WeightedNode(Fixtures.NodeB);
        var d = new WeightedNode(Fixtures.NodeD);
        var e = new WeightedNode(Fixtures.NodeE);
        a.Edges.Add((1, b));
        d.Edges.Add((1, e));
        e.Edges.Add((Fixtures.OutsideCycleWeightEToD, d));

        var succeeded = BellmanFord.TryComputeDistances<WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            [a, b], a, out var distances);

        Assert.True(succeeded);
        Assert.Equal(0, distances[a]);
        Assert.Equal(1, distances[b]);
    }

    [Fact]
    public void TryComputeDistances_Universe_AnswersWhatTheListAnswers()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();

        var succeeded = BellmanFord.TryComputeDistances<
            ArrayVertices<WeightedNode>, WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            new ArrayVertices<WeightedNode>([a, b, c, d]), a, out var distances);

        Assert.True(succeeded);
        Assert.Equal(0, distances[a]);
        Assert.Equal(1, distances[b]);
        Assert.Equal(Fixtures.SampleExpectedDistanceToC, distances[c]);
        Assert.Equal(Fixtures.SampleExpectedDistanceToD, distances[d]);
    }

    [Fact]
    public void TryComputeDistances_UniverseWithNegativeCycle_ReturnsFalse()
    {
        var a = new WeightedNode(Fixtures.NodeA);
        var b = new WeightedNode(Fixtures.NodeB);
        var c = new WeightedNode(Fixtures.NodeC);
        a.Edges.Add((1, b));
        b.Edges.Add((1, c));
        c.Edges.Add((Fixtures.CycleWeightCToB, b));

        var succeeded = BellmanFord.TryComputeDistances<
            ArrayVertices<WeightedNode>, WeightedNode, WeightedTopology, ListEdges<WeightedNode, int>, int>(
            new ArrayVertices<WeightedNode>([a, b, c]), a, out _);

        Assert.False(succeeded);
    }

    [Fact]
    public void TryComputeDistances_InstanceOverload_AnswersWhatTheStaticOverloadAnswers()
    {
        var (a, b, c, d) = WeightedGraphs.SampleGraph();

        var succeeded = BellmanFord.TryComputeDistances<
            StaticWeightedSuccessors<WeightedTopology, WeightedNode, ListEdges<WeightedNode, int>, int>,
            ArrayVertices<WeightedNode>, WeightedNode, ListEdges<WeightedNode, int>, int>(
            default, new ArrayVertices<WeightedNode>([a, b, c, d]), a, out var distances);

        Assert.True(succeeded);
        Assert.Equal(0, distances[a]);
        Assert.Equal(1, distances[b]);
        Assert.Equal(Fixtures.SampleExpectedDistanceToC, distances[c]);
        Assert.Equal(Fixtures.SampleExpectedDistanceToD, distances[d]);
    }

    [Fact]
    public void TryComputeDistances_ValueVertexTable_AnswersWhatTheReferenceGraphAnswers()
    {
        var succeeded = BellmanFord.TryComputeDistances<
            TableSuccessors, ArrayVertices<TableVertex>, TableVertex, TableSuccessors.Edges, int>(
            TableWeightedGraphs.Sample(),
            new ArrayVertices<TableVertex>(TableWeightedGraphs.Vertices()),
            new TableVertex(0),
            out var distances);

        Assert.True(succeeded);
        Assert.Equal(0, distances[new TableVertex(0)]);
        Assert.Equal(1, distances[new TableVertex(1)]);
        Assert.Equal(3, distances[new TableVertex(2)]);
        Assert.Equal(4, distances[new TableVertex(3)]);
    }

    [Fact]
    public void TryComputeDistances_ValueVertexNegativeCycle_ReturnsFalse()
    {
        var succeeded = BellmanFord.TryComputeDistances<
            TableSuccessors, ArrayVertices<TableVertex>, TableVertex, TableSuccessors.Edges, int>(
            TableWeightedGraphs.NegativeCycle(),
            new ArrayVertices<TableVertex>([new TableVertex(0), new TableVertex(1), new TableVertex(2)]),
            new TableVertex(0),
            out _);

        Assert.False(succeeded);
    }

    /// <summary>
    /// The node labels, edge weights and expected distances these tests use, named once
    /// so a second test does not have to reach into a neighbour's body for them.
    /// </summary>
    private static class Fixtures
    {
        public const string NodeA = "A";
        public const string NodeB = "B";
        public const string NodeC = "C";
        public const string NodeD = "D";
        public const string NodeE = "E";
        public const string NodeZ = "Z";

        public const int SampleExpectedDistanceToC = 3;
        public const int SampleExpectedDistanceToD = 4;

        public const int NegativeEdgeWeightAToB = 4;
        public const int NegativeEdgeWeightBToC = -2;
        public const int NegativeEdgeExpectedDistanceToB = 4;
        public const int NegativeEdgeExpectedDistanceToC = 2;

        public const int CycleWeightCToB = -3;
        public const int OutsideCycleWeightEToD = -3;
    }
}
