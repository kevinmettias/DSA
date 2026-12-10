using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PredecessorUseBenchmarks: built ahead, the reversed lists total what the build-and-use class's
// do on the same graph and pairs, and every other reverse relation totals what they do.
public sealed partial class PredecessorUseBenchmarksTests
{
    public static TheoryData<int> VertexCounts { get; } = [1_000, 4_000];

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Reversed_AnswersTheBuildAndUseClass(int vertexCount)
    {
        var buildAndUse = new PredecessorImplementationBenchmarks { VertexCount = vertexCount };
        buildAndUse.Setup();

        Assert.Equal(buildAndUse.Reversed(), BuildHarness(vertexCount).Reversed());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Setup_CalledAgain_AnswersTheSame(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);
        var first = harness.Reversed();
        harness.Setup();

        Assert.Equal(first, harness.Reversed());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Compressed_AnswersTheReversedLists(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.Reversed(), harness.Compressed());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Symmetric_AnswersTheReversedLists(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.Reversed(), harness.Symmetric());
    }

    [Theory]
    [MemberData(nameof(VertexCounts))]
    public void Scanned_AnswersTheReversedLists(int vertexCount)
    {
        var harness = BuildHarness(vertexCount);

        Assert.Equal(harness.Reversed(), harness.Scanned());
    }

    private static PredecessorUseBenchmarks BuildHarness(int vertexCount)
    {
        var harness = new PredecessorUseBenchmarks { VertexCount = vertexCount };
        harness.Setup();

        return harness;
    }
}
