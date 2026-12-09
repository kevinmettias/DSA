using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for PointAddImplementationBenchmarks: with nonnegative values and deltas no sum is negative, and
// every other implementation answers exactly what the Fenwick tree does.
public sealed partial class PointAddImplementationBenchmarksTests
{
    private const int ShortLength = 1_000;

    public static TheoryData<int> Lengths { get; } = [1_000, 16_000];

    [Fact]
    public void Fenwick_NonnegativeInputs_GiveNoNegativeSum() => Assert.All(BuildHarness(ShortLength).Fenwick(), sum => Assert.True(sum >= 0));

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(ShortLength);
        var first = harness.Fenwick();
        harness.Setup();

        Assert.Equal(first, harness.Fenwick());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void SumFenwick_AnswersTheFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Fenwick(), harness.SumFenwick());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void AccumulatingSegmentTree_AnswersTheFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Fenwick(), harness.AccumulatingSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void AccumulatingSumSegmentTree_AnswersTheFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Fenwick(), harness.AccumulatingSumSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void AccumulatingBottomUp_AnswersTheFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Fenwick(), harness.AccumulatingBottomUp());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void SqrtBlocks_AnswersTheFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Fenwick(), harness.SqrtBlocks());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void PlainArray_AnswersTheFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.Fenwick(), harness.PlainArray());
    }

    private static PointAddImplementationBenchmarks BuildHarness(int length)
    {
        var harness = new PointAddImplementationBenchmarks { Length = length };
        harness.Setup();

        return harness;
    }
}
