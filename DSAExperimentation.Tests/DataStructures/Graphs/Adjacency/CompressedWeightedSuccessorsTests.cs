using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The compressed graph's witness hands back the vertex's run; the contract suite holds the rest.
public sealed partial class CompressedWeightedSuccessorsTests
{
    [Fact]
    public void Successors_IsTheVertexsRun() =>
        Assert.Equal(1, new CompressedWeightedSuccessors<int>(new CompressedWeightedGraph<int>(2, [(1, 0, 2)])).Successors(1).Count);
}
