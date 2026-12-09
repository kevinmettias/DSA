using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for WeightedRepresentationBenchmarks: the forest over the adjacency array weighs something, and
// every other arm's forest weighs the same.
public sealed partial class WeightedRepresentationBenchmarksTests
{
    [Theory]
    [InlineData(1_000)]
    [InlineData(50_000)]
    public void KruskalOverAdjacencyArray_WeighsAPositiveTotal(int vertexCount) =>
        Assert.True(BuildHarness(vertexCount).KruskalOverAdjacencyArray() > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameGraph()
    {
        var harness = BuildHarness(1_000);
        var first = harness.KruskalOverAdjacencyArray();
        harness.Setup();

        Assert.Equal(first, harness.KruskalOverAdjacencyArray());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(50_000)]
    public void KruskalOverCompressed_WeighsAsTheBaseline(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.KruskalOverAdjacencyArray(), harness.KruskalOverCompressed());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(50_000)]
    public void PrimOverAdjacencyArray_WeighsAsTheBaseline(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.KruskalOverAdjacencyArray(), harness.PrimOverAdjacencyArray());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(50_000)]
    public void PrimOverCompressed_WeighsAsTheBaseline(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.KruskalOverAdjacencyArray(), harness.PrimOverCompressed());
    }

    private static WeightedRepresentationBenchmarks BuildHarness(int vertexCount)
    {
        var harness = new WeightedRepresentationBenchmarks { VertexCount = vertexCount };
        harness.Setup();

        return harness;
    }
}
