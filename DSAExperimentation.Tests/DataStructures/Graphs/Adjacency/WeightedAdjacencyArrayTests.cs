using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The weighted adjacency array hands back a vertex's own list of edges; the contract suite holds the rest.
public sealed partial class WeightedAdjacencyArrayTests
{
    [Fact]
    public void Successors_IsTheVertexsList()
    {
        List<(int Weight, int Target)>[] adjacency = [[(4, 1)], []];

        Assert.Equal((4, 1), new WeightedAdjacencyArray<int>(adjacency).Successors(0).Get(0));
    }
}
