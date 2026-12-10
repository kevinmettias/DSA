using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RectangleQueryUseBenchmarks: built ahead, the matrix prefix sums total what the build-and-use
// class's do on the same matrix and radius, and every other implementation totals what they do (the row arms over
// Fenwick trees, sum Fenwick trees and square-root blocks, and the scan, in RectangleQueryUseBenchmarksTests.Rows).
public sealed partial class RectangleQueryUseBenchmarksTests
{
    public static TheoryData<int, int> Workloads { get; } = new()
    {
        { 64, 1 },
        { 64, 16 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void MatrixPrefix_AnswersTheBuildAndUseClass(int side, int radius)
    {
        var buildAndUse = new RectangleQueryImplementationBenchmarks { Side = side, Radius = radius };
        buildAndUse.Setup();

        Assert.Equal(buildAndUse.MatrixPrefix(), BuildHarness(side, radius).MatrixPrefix());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_AnswersTheSame(int side, int radius)
    {
        var harness = BuildHarness(side, radius);
        var first = harness.MatrixPrefix();
        harness.Setup();

        Assert.Equal(first, harness.MatrixPrefix());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowPrefix_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowPrefix());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowsOfPrefixSums_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowsOfPrefixSums());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void MatrixFenwick_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.MatrixFenwick());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowFenwick_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowFenwick());
    }

    private static RectangleQueryUseBenchmarks BuildHarness(int side, int radius)
    {
        var harness = new RectangleQueryUseBenchmarks { Side = side, Radius = radius };
        harness.Setup();

        return harness;
    }
}
