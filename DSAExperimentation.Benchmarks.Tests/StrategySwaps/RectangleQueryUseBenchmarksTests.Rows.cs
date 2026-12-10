namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The row arms over point-add structures, and the scan, each totalling what the matrix prefix sums do.
public sealed partial class RectangleQueryUseBenchmarksTests
{
    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowsOfFenwickTrees_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowsOfFenwickTrees());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowsOfSumFenwickTrees_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowsOfSumFenwickTrees());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowsOfSqrtBlocks_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowsOfSqrtBlocks());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Scan_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.Scan());
    }
}
