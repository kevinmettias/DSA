using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for SpatialCountUseBenchmarks: filled ahead with every point, the k-d tree finds points in some
// rectangle, and every other counter counts what it does.
public sealed partial class SpatialCountUseBenchmarksTests
{
    public static TheoryData<int> PointCounts { get; } = [1_000, 16_000];

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void KdTree_SomeRectangleHoldsAPoint(int points) => Assert.Contains(BuildHarness(points).KdTree(), count => count > 0);

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void Setup_CalledAgain_AnswersTheSame(int points)
    {
        var harness = BuildHarness(points);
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
    public void CountsInSqrtBlockRows_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.CountsInSqrtBlockRows());
    }

    [Theory]
    [MemberData(nameof(PointCounts))]
    public void Listed_AnswersTheKdTree(int points)
    {
        var harness = BuildHarness(points);

        Assert.Equal(harness.KdTree(), harness.Listed());
    }

    private static SpatialCountUseBenchmarks BuildHarness(int points)
    {
        var harness = new SpatialCountUseBenchmarks { Points = points };
        harness.Setup();

        return harness;
    }
}
