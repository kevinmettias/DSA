using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The weighted workload holds one graph twice: each vertex's compressed run is its adjacency list, in order.
public sealed partial class WeightedGraphWorkloadTests
{
    private const int VertexCount = 20;

    [Fact]
    public void Build_TheCompressedRuns_AreTheAdjacencyLists()
    {
        var workload = WeightedGraphWorkload.Build(VertexCount);

        Assert.All(
            Enumerable.Range(0, VertexCount),
            vertex => Assert.Equal(
                workload.Adjacency[vertex],
                Enumerable.Range(0, workload.Compressed.OutDegreeOf(vertex)).Select(index => workload.Compressed.EdgeOf(vertex, index))));
    }

    [Fact]
    public void VertexCount_IsTheCountGiven() => Assert.Equal(VertexCount, WeightedGraphWorkload.Build(VertexCount).VertexCount);
}
