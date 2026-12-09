using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for SpatialCountImplementationBenchmarks: no count exceeds the points added so far, and every
// other implementation answers exactly what the k-d tree does.
public sealed partial class SpatialCountImplementationBenchmarksTests
{
    private const int FewPoints = 1_000;

    public static TheoryData<int> PointCounts { get; } = [1_000, 16_000];

    [Fact]
    public void KdTree_NoCountExceedsThePointsAddedSoFar() => Assert.All(BuildHarness(FewPoints).KdTree().Select((count, step) => (count, step)), answer => Assert.True(answer.count <= answer.step + 1));

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(FewPoints);
        var first = harness.KdTree();
        harness.Setup();

        Assert.Equal(first, harness.KdTree());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void Buckets_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.Buckets());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void CountsInMatrixFenwick_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.CountsInMatrixFenwick());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void CountsInRowFenwick_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.CountsInRowFenwick());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void CountsInSumFenwickRows_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.CountsInSumFenwickRows());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void Listed_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.Listed());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void CountsInSqrtBlockRows_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.CountsInSqrtBlockRows());
    }

    private static SpatialCountImplementationBenchmarks BuildHarness(int points)
    {
        var harness = new SpatialCountImplementationBenchmarks { Points = points };
        harness.Setup();

        return harness;
    }
}
