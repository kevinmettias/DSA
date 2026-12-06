using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

public sealed partial class HammingTopologyTests
{
    [Fact]
    public void GetChildren_ExposesTheNodesOwnNeighbours()
    {
        var node = NodeIn("aa", ["ab", "ba"]);

        var children = HammingTopology.GetChildren(node);

        var childValues = Enumerable.Range(0, children.Count)
            .Select(i => children.Get(i).Value)
            .OrderBy(v => v, StringComparer.Ordinal);

        Assert.Equal(node.Neighbors.Count, children.Count);
        Assert.Equal(["ab", "ba"], childValues);
    }

    [Fact]
    public void GetChildren_IsolatedNode_ReturnsNoChildren()
    {
        var node = NodeIn("aa", ["zz"]);

        Assert.Equal(0, HammingTopology.GetChildren(node).Count);
    }

    // The value-vertex relation answers the node topology's own children on the same nodes: the same
    // count, in the same set, so the two witnesses are held to one relation.
    [Fact]
    public void Successors_ExposesTheNodesOwnNeighbours()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ba"]);
        var found = graph.TryGetNode("aa", out var node);
        Assert.True(found);

        var children = SuccessorsOf(graph, ["ab", "ba"]).Successors("aa");
        var childValues = Enumerable.Range(0, children.Count)
            .Select(children.Get)
            .OrderBy(value => value, StringComparer.Ordinal);

        Assert.Equal(node.Neighbors.Count, children.Count);
        Assert.Equal(["ab", "ba"], childValues);
    }

    [Fact]
    public void Successors_IsolatedNode_ReturnsNoChildren()
    {
        var graph = HammingGraph.Build("aa", ["zz"]);

        var children = SuccessorsOf(graph, ["zz"]).Successors("aa");

        Assert.Equal(0, children.Count);
    }

    private static HammingSuccessors SuccessorsOf(HammingGraph graph, string[] values)
    {
        var representation = HammingValues.Build(graph, values);

        return new HammingSuccessors(HammingValueGraph.Build(graph, representation));
    }

    // The arrangement both tests open with - build the graph, find the state in it,
    // and insist the state was reachable - named once so the node it yields threads
    // into every assertion below instead of being re-found in each body.
    private static HammingNode NodeIn(string state, string[] values)
    {
        var graph = HammingGraph.Build(state, values);

        var found = graph.TryGetNode(state, out var node);
        Assert.True(found);

        return node;
    }
}
