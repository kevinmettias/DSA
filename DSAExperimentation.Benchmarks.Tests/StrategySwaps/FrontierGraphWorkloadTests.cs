using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The frontier graph: the vertex count it was asked for, every edge given both ways.
public sealed partial class FrontierGraphWorkloadTests
{
    private const int Vertices = 50;
    private const int EdgesPerVertex = 3;
    private const int BothWays = 2;

    [Fact]
    public void Build_KeepsTheVertexCount() => Assert.Equal(Vertices, FrontierGraphWorkload.Build(Vertices, EdgesPerVertex).VertexCount);

    [Fact]
    public void Build_GivesEachEdgeBothWays()
    {
        var successors = new CompressedWeightedSuccessors<int>(FrontierGraphWorkload.Build(Vertices, EdgesPerVertex).Graph);

        Assert.Equal(Vertices * EdgesPerVertex * BothWays, Enumerable.Range(0, Vertices).Sum(vertex => successors.Successors(vertex).Count));
    }
}
