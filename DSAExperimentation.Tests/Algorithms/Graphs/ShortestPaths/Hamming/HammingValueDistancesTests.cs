using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Hamming;

// The value-vertex distances: the map and the one-target search over a built representation, and the
// generated-mutation search over the allowed values plus the start.
public sealed partial class HammingValueDistancesTests
{
    [Fact]
    public void From_LabelsTheRootWithZero()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);
        var values = HammingValues.Build(graph, ["hot", "dot", "dog", "cog"]);

        var distances = HammingValueDistances.From(
            new HammingSuccessors(HammingValueGraph.Build(graph, values)), new HammingVertices(values), graph.Root.Value);

        Assert.Equal(0, distances["hit"]);
    }

    [Fact]
    public void From_LabelsADistantValueWithItsEdgeCount()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);
        var values = HammingValues.Build(graph, ["hot", "dot", "dog", "cog"]);

        var distances = HammingValueDistances.From(
            new HammingSuccessors(HammingValueGraph.Build(graph, values)), new HammingVertices(values), graph.Root.Value);

        Assert.Equal(4, distances["cog"]);
    }

    [Fact]
    public void To_ReachableTarget_CountsItsEdits()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog", "cog"]);
        var values = HammingValues.Build(graph, ["hot", "dot", "dog", "cog"]);

        var distance = HammingValueDistances.To(
            new HammingSuccessors(HammingValueGraph.Build(graph, values)), new HammingVertices(values), graph.Root.Value, "cog");

        Assert.Equal(4, distance);
    }

    [Fact]
    public void To_TargetInAnotherComponent_IsNull()
    {
        var graph = HammingGraph.Build("aaa", ["aab", "zzz"]);
        var values = HammingValues.Build(graph, ["aab", "zzz"]);

        var distance = HammingValueDistances.To(
            new HammingSuccessors(HammingValueGraph.Build(graph, values)), new HammingVertices(values), graph.Root.Value, "zzz");

        Assert.Null(distance);
    }

    [Fact]
    public void MutationDistance_ReachableTarget_CountsItsMutations()
        => Assert.Equal(4, MutationDistance("hit", "cog", ["hot", "dot", "dog", "cog"]));

    [Fact]
    public void MutationDistance_StartItself_IsZero()
        => Assert.Equal(0, MutationDistance("aaa", "aaa", ["aaa"]));

    // The universe ranks every allowed value plus the start, because the dense guard indexes by rank and
    // the start need not be allowed; the successors filter the same mutations the set holds.
    private static int? MutationDistance(string start, string target, string[] allowed)
    {
        var vertices = new HammingVertices(HammingValues.Build([start, .. allowed]));

        return HammingValueDistances.MutationDistance(
            new HammingMutationSuccessors<EnglishLowercase>(new Set<string>(allowed)),
            vertices,
            new MutationStart(start),
            new MutationTarget(target));
    }
}
