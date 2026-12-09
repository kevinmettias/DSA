using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PredecessorImplementationBenchmarks: the pairs are mostly reachable, and every other reverse
// arm gives exactly the distances the reversal into lists does.
public sealed partial class PredecessorImplementationBenchmarksTests
{
    private const int FewVertices = 1_000;

    public static TheoryData<int> VertexCounts { get; } = [1_000, 4_000];

    [Fact]
    public void Reversed_SeededPairs_SumToAPositiveDistance() => Assert.True(BuildHarness(FewVertices).Reversed() > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameGraphAndPairs()
    {
        var harness = BuildHarness(FewVertices);
        var first = harness.Reversed();
        harness.Setup();

        Assert.Equal(first, harness.Reversed());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Compressed_AnswersTheReversal(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.Reversed(), harness.Compressed());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Symmetric_AnswersTheReversal(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.Reversed(), harness.Symmetric());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Scanned_AnswersTheReversal(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.Reversed(), harness.Scanned());
    }

    private static PredecessorImplementationBenchmarks BuildHarness(int vertexCount)
    {
        var harness = new PredecessorImplementationBenchmarks { VertexCount = vertexCount };
        harness.Setup();

        return harness;
    }
}
