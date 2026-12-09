using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PointAddRectangleQueryBenchmarks: the script's totals grow as its deltas land, and every
// other implementation answers exactly what the two-dimensional Fenwick tree does.
public sealed partial class PointAddRectangleQueryBenchmarksTests
{
    private const int SmallSide = 64;

    public static TheoryData<int> Sides { get; } = [64, 256];

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(SmallSide);
        var first = harness.MatrixFenwick();
        harness.Setup();

        Assert.Equal(first, harness.MatrixFenwick());
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void RowFenwick_AnswersTheMatrixFenwickTree(int side)
    {
        var harness = BuildHarness(side);

        Assert.Equal(harness.MatrixFenwick(), harness.RowFenwick());
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void RowsOfFenwickTrees_AnswersTheMatrixFenwickTree(int side)
    {
        var harness = BuildHarness(side);

        Assert.Equal(harness.MatrixFenwick(), harness.RowsOfFenwickTrees());
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void RowsOfSumFenwickTrees_AnswersTheMatrixFenwickTree(int side)
    {
        var harness = BuildHarness(side);

        Assert.Equal(harness.MatrixFenwick(), harness.RowsOfSumFenwickTrees());
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void Scan_AnswersTheMatrixFenwickTree(int side)
    {
        var harness = BuildHarness(side);

        Assert.Equal(harness.MatrixFenwick(), harness.Scan());
    }

    [Fact]
    public void MatrixFenwick_RunTwice_AnswersTheSame()
    {
        var harness = BuildHarness(SmallSide);

        Assert.Equal(harness.MatrixFenwick(), harness.MatrixFenwick());
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void RowsOfSqrtBlocks_AnswersTheMatrixFenwickTree(int side)
    {
        var harness = BuildHarness(side);

        Assert.Equal(harness.MatrixFenwick(), harness.RowsOfSqrtBlocks());
    }

    [Theory]
    [MemberData(nameof(Sides))]
    public void RowsOfAccumulatingSumSegmentTrees_AnswersTheMatrixFenwickTree(int side)
    {
        var harness = BuildHarness(side);

        Assert.Equal(harness.MatrixFenwick(), harness.RowsOfAccumulatingSumSegmentTrees());
    }

    private static PointAddRectangleQueryBenchmarks BuildHarness(int side)
    {
        var harness = new PointAddRectangleQueryBenchmarks { Side = side };
        harness.Setup();

        return harness;
    }
}
