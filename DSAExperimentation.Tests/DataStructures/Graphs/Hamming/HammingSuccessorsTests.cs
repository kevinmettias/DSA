using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

// The value-vertex adjacency is the reference graph's own relation: a value's successors are its
// node's neighbour values, and a value the representation does not rank has no edge to answer.
public sealed partial class HammingSuccessorsTests
{
    [Fact]
    public void Successors_AreTheNodesOwnNeighbourValues()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ba"]);
        var successors = SuccessorsOf(graph, ["ab", "ba"]);

        var children = successors.Successors("aa");
        var byValue = Enumerable.Range(0, children.Count)
            .Select(children.Get)
            .OrderBy(value => value, StringComparer.Ordinal);

        Assert.Equal(["ab", "ba"], byValue);
    }

    [Fact]
    public void Successors_AValueOutsideTheRepresentation_Throws()
    {
        var successors = SuccessorsOf(HammingGraph.Build("aa", ["ab"]), ["ab"]);

        Assert.Throws<ArgumentException>(() => successors.Successors("zz"));
    }

    private static HammingSuccessors SuccessorsOf(HammingGraph graph, string[] values)
    {
        var representation = HammingValues.Build(graph, values);

        return new HammingSuccessors(HammingValueGraph.Build(graph, representation));
    }
}
