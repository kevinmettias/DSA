using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

// The value representation re-keys the reference graph's own wiring: each rank's neighbour list is its
// node's Neighbors' values, the universe it carries is the one it was built over, and a value the
// graph does not hold has no edge to answer.
public sealed partial class HammingValueGraphTests
{
    [Fact]
    public void Build_KeepsTheValuesItWasGiven()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ba"]);
        var values = HammingValues.Build(graph, ["ab", "ba"]);

        Assert.Same(values, HammingValueGraph.Build(graph, values).Values);
    }

    [Fact]
    public void NeighborsAt_IsTheNodesOwnNeighbourValues()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ba"]);
        var values = HammingValues.Build(graph, ["ab", "ba"]);
        var representation = HammingValueGraph.Build(graph, values);
        var found = graph.TryGetNode("aa", out var node);
        Assert.True(found);
        Assert.True(values.TryRankOf("aa", out var rank));

        var byValue = representation.NeighborsAt(rank).OrderBy(value => value, StringComparer.Ordinal);

        Assert.Equal(node.Neighbors.Select(neighbor => neighbor.Value).OrderBy(value => value, StringComparer.Ordinal), byValue);
    }

    [Fact]
    public void NeighborsAt_AValueTheGraphDoesNotHold_IsEmpty()
    {
        var graph = HammingGraph.Build("aa", ["ab"]);
        var values = HammingValues.Build(graph, ["ab", "zz"]);
        var representation = HammingValueGraph.Build(graph, values);
        Assert.True(values.TryRankOf("zz", out var rank));

        Assert.Empty(representation.NeighborsAt(rank));
    }
}
