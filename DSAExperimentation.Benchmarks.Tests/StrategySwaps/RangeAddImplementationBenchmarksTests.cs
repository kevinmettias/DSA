using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RangeAddImplementationBenchmarks: with only positive deltas no sum falls below zero, and
// every other implementation answers exactly what the range Fenwick tree does.
public sealed partial class RangeAddImplementationBenchmarksTests
{
    private const int SmallLength = 1_000;

    public static TheoryData<int> Lengths { get; } = [1_000, 16_000];

    [Fact]
    public void RangeFenwick_PositiveDeltas_GiveNoNegativeSum() => Assert.All(BuildHarness(SmallLength).RangeFenwick(), sum => Assert.True(sum >= 0));

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(SmallLength);
        var first = harness.RangeFenwick();
        harness.Setup();

        Assert.Equal(first, harness.RangeFenwick());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void LazySegment_AnswersTheRangeFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.RangeFenwick(), harness.LazySegment());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void DifferencesInFenwickTrees_AnswersTheRangeFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.RangeFenwick(), harness.DifferencesInFenwickTrees());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void DifferencesInSumFenwickTrees_AnswersTheRangeFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.RangeFenwick(), harness.DifferencesInSumFenwickTrees());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void SumRangeFenwick_AnswersTheRangeFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.RangeFenwick(), harness.SumRangeFenwick());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void PlainArray_AnswersTheRangeFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.RangeFenwick(), harness.PlainArray());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void DifferencesInSqrtBlocks_AnswersTheRangeFenwickTree(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.RangeFenwick(), harness.DifferencesInSqrtBlocks());
    }

    private static RangeAddImplementationBenchmarks BuildHarness(int length)
    {
        var harness = new RangeAddImplementationBenchmarks { Length = length };
        harness.Setup();

        return harness;
    }
}
