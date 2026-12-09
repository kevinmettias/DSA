using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for KruskalPartitionBenchmarks: the standard partition spans every vertex Kruskal reaches with
// at most one edge fewer than the vertex count, and every other partition accepts exactly its edges.
public sealed partial class KruskalPartitionBenchmarksTests
{
    [Theory]
    [InlineData(500)]
    [InlineData(2_000)]
    public void StandardDisjointSet_AcceptsFewerEdgesThanVertices(int vertexCount) =>
        Assert.True(BuildHarness(vertexCount).StandardDisjointSet().Count < vertexCount);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameGraph()
    {
        var harness = BuildHarness(500);
        var first = harness.StandardDisjointSet();
        harness.Setup();

        Assert.Equal(first, harness.StandardDisjointSet());
    }

    [Theory]
    [InlineData(500)]
    [InlineData(2_000)]
    public void ForestBySizeHalved_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.ForestBySizeHalved());
    }

    [Theory]
    [InlineData(500)]
    [InlineData(2_000)]
    public void ForestNaiveUncompressed_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.ForestNaiveUncompressed());
    }

    [Theory]
    [InlineData(500)]
    [InlineData(2_000)]
    public void QuickFindLabels_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.QuickFindLabels());
    }

    [Theory]
    [InlineData(500)]
    [InlineData(2_000)]
    public void Reachability_AcceptsTheStandardEdges(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.StandardDisjointSet(), harness.Reachability());
    }

    private static KruskalPartitionBenchmarks BuildHarness(int vertexCount)
    {
        var harness = new KruskalPartitionBenchmarks { VertexCount = vertexCount };
        harness.Setup();

        return harness;
    }
}
