using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RectangleQueryImplementationBenchmarks: a radius that covers the matrix gives every cell the
// whole total, and every other implementation answers exactly what the matrix prefix sums do.
public sealed partial class RectangleQueryImplementationBenchmarksTests
{
    private const int SmallSide = 64;

    public static TheoryData<int, int> Workloads { get; } = new()
    {
        { 64, 1 },
        { 64, 16 },
        { 256, 1 },
        { 256, 16 },
    };

    [Fact]
    public void MatrixPrefix_ARadiusCoveringTheMatrix_GivesEveryCellTheWholeTotal()
    {
        var blocks = BuildHarness(SmallSide, SmallSide).MatrixPrefix();

        Assert.All(blocks.SelectMany(row => row), total => Assert.Equal(blocks[0][0], total));
    }

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(SmallSide, 1);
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
    public void Scan_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.Scan());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void RowsOfSqrtBlocks_AnswersTheMatrixPrefixSums(int side, int radius)
    {
        var harness = BuildHarness(side, radius);

        Assert.Equal(harness.MatrixPrefix(), harness.RowsOfSqrtBlocks());
    }

    private static RectangleQueryImplementationBenchmarks BuildHarness(int side, int radius)
    {
        var harness = new RectangleQueryImplementationBenchmarks { Side = side, Radius = radius };
        harness.Setup();

        return harness;
    }
}
