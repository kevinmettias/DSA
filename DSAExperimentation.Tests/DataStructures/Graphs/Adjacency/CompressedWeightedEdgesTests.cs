using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// One vertex's compressed edges read its run in place.
public sealed partial class CompressedWeightedEdgesTests
{
    private static readonly CompressedWeightedGraph<int> Graph = new(2, [(0, 1, 9), (0, 0, 3)]);

    [Fact]
    public void Count_IsTheOutDegree() => Assert.Equal(2, new CompressedWeightedEdges<int>(Graph, 0).Count);

    [Fact]
    public void Get_IsTheWeightAndTarget() => Assert.Equal((9, 1), new CompressedWeightedEdges<int>(Graph, 0).Get(0));
}
