using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Hamming;

public sealed partial class HammingDistancesTests
{
    [Fact]
    public void From_LabelsTheRootWithZero()
    {
        var graph = HammingGraph.Build("aa", ["ab"]);

        var distances = HammingDistances.From(graph.Root);

        Assert.Equal(0, distances[graph.Root]);
    }

    [Fact]
    public void From_LabelsEveryReachableNodeWithItsEdgeCount()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);

        AssertDistanceTo(graph, "cog", 4);
    }

    [Fact]
    public void From_OmitsNodesInOtherComponents()
    {
        // "zzz" shares no one-character edge with the "aaa" component.
        var graph = HammingGraph.Build("aaa", ["aab", "zzz"]);

        var distances = HammingDistances.From(graph.Root);
        var found = graph.TryGetNode("zzz", out var isolated);

        Assert.True(found);
        Assert.False(distances.ContainsKey(isolated));
    }

    [Fact]
    public void From_ReportsBreadthFirstDistanceNotDiscoveryOrder()
    {
        // Both "ab" and "ba" sit one step from "aa"; "bb" sits two away via either.
        var graph = HammingGraph.Build("aa", ["ab", "ba", "bb"]);

        AssertDistanceTo(graph, "bb", 2);
    }

    [Fact]
    public void To_ReachableTarget_CountsItsEdits()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);
        graph.TryGetNode("cog", out var target);

        Assert.Equal(4, HammingDistances.To(graph.Root, target));
    }

    // "zzz" shares no one-character edge with the "aaa" component.
    [Fact]
    public void To_TargetInAnotherComponent_IsNull()
    {
        var graph = HammingGraph.Build("aaa", ["aab", "zzz"]);
        graph.TryGetNode("zzz", out var isolated);

        Assert.Null(HammingDistances.To(graph.Root, isolated));
    }

    // The value-vertex arm answers what the node walk answers on the same graphs: the same map by value,
    // and the same counts. The universe holds the graph's values plus its root, so every node the walk
    // reaches is ranked by the value walk.
    [Fact]
    public void From_ValueVertex_LabelsTheRootWithZero()
    {
        var graph = HammingGraph.Build("aa", ["ab"]);

        AssertValueVertexAgreesWithTheNodeWalk(graph, ["ab"]);
        Assert.Equal(0, ValueDistancesFrom(graph, ["ab"])[graph.Root.Value]);
    }

    [Fact]
    public void From_ValueVertex_LabelsEveryReachableNodeWithItsEdgeCount()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);

        AssertValueVertexAgreesWithTheNodeWalk(graph, ["hot", "dot", "dog", "cog"]);
        Assert.Equal(4, ValueDistancesFrom(graph, ["hot", "dot", "dog", "cog"])["cog"]);
    }

    [Fact]
    public void From_ValueVertex_OmitsNodesInOtherComponents()
    {
        var graph = HammingGraph.Build("aaa", ["aab", "zzz"]);

        AssertValueVertexAgreesWithTheNodeWalk(graph, ["aab", "zzz"]);
        Assert.False(ValueDistancesFrom(graph, ["aab", "zzz"]).ContainsKey("zzz"));
    }

    [Fact]
    public void From_ValueVertex_ReportsBreadthFirstDistanceNotDiscoveryOrder()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ba", "bb"]);

        AssertValueVertexAgreesWithTheNodeWalk(graph, ["ab", "ba", "bb"]);
        Assert.Equal(2, ValueDistancesFrom(graph, ["ab", "ba", "bb"])["bb"]);
    }

    [Fact]
    public void To_ValueVertex_ReachableTarget_CountsItsEdits()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);

        AssertValueVertexToAgreesWithTheNodeWalk(graph, ["hot", "dot", "dog", "cog"], "cog");
        Assert.Equal(4, ValueDistanceTo(graph, ["hot", "dot", "dog", "cog"], "cog"));
    }

    [Fact]
    public void To_ValueVertex_TargetInAnotherComponent_IsNull()
    {
        var graph = HammingGraph.Build("aaa", ["aab", "zzz"]);

        AssertValueVertexToAgreesWithTheNodeWalk(graph, ["aab", "zzz"], "zzz");
        Assert.Null(ValueDistanceTo(graph, ["aab", "zzz"], "zzz"));
    }

    private static Dictionary<string, int> ValueDistancesFrom(HammingGraph graph, string[] values)
    {
        var representation = HammingValues.Build(graph, values);

        return HammingValueDistances.From(
            new HammingSuccessors(HammingValueGraph.Build(graph, representation)),
            new HammingVertices(representation),
            graph.Root.Value);
    }

    private static int? ValueDistanceTo(HammingGraph graph, string[] values, string target)
    {
        var representation = HammingValues.Build(graph, values);

        return HammingValueDistances.To(
            new HammingSuccessors(HammingValueGraph.Build(graph, representation)),
            new HammingVertices(representation),
            graph.Root.Value,
            target);
    }

    private static void AssertValueVertexAgreesWithTheNodeWalk(HammingGraph graph, string[] values) =>
        Assert.Equal(ByValue(HammingDistances.From(graph.Root)), ByValue(ValueDistancesFrom(graph, values)));

    private static void AssertValueVertexToAgreesWithTheNodeWalk(HammingGraph graph, string[] values, string targetLabel)
    {
        var found = graph.TryGetNode(targetLabel, out var target);
        Assert.True(found);

        Assert.Equal(HammingDistances.To(graph.Root, target), ValueDistanceTo(graph, values, targetLabel));
    }

    private static SortedDictionary<string, int> ByValue(Dictionary<HammingNode, int> distances) =>
        new(distances.ToDictionary(pair => pair.Key.Value, pair => pair.Value, StringComparer.Ordinal), StringComparer.Ordinal);

    private static SortedDictionary<string, int> ByValue(Dictionary<string, int> distances) =>
        new(distances, StringComparer.Ordinal);

    // The named node has to come back at the given number of one-character edits: the BFS
    // edge count from the root, not the order in which the walk discovered it.
    private static void AssertDistanceTo(HammingGraph graph, string label, int expected)
    {
        var distances = HammingDistances.From(graph.Root);
        var found = graph.TryGetNode(label, out var node);

        Assert.True(found);
        Assert.Equal(expected, distances[node]);
    }
}
