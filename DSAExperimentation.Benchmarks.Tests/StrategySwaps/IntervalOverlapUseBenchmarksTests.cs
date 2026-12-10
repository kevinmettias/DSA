using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for IntervalOverlapUseBenchmarks: asked of the finished calendar, the probes both overlap and miss,
// and every other implementation answers exactly what the merged sorted array does.
public sealed partial class IntervalOverlapUseBenchmarksTests
{
    private const int SmallCount = 1_000;

    public static TheoryData<int> Counts { get; } = [1_000, 10_000];

    [Theory]
    [MemberData(nameof(Counts))]
    public void Merged_TheProbes_SomeOverlapAndSomeMiss(int count)
    {
        var overlaps = BuildHarness(count).Merged();

        Assert.Equal((true, true), (overlaps.Contains(true), overlaps.Contains(false)));
    }

    [Fact]
    public void Setup_CalledAgain_AnswersTheSame()
    {
        var harness = BuildHarness(SmallCount);
        var first = harness.Merged();
        harness.Setup();

        Assert.Equal(first, harness.Merged());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void Tree_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.Tree());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void CoverageInRangeFenwick_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.CoverageInRangeFenwick());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void CoverageInSumRangeFenwick_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.CoverageInSumRangeFenwick());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void CoverageInLazySegment_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.CoverageInLazySegment());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void CoverageInDifferenceTrees_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.CoverageInDifferenceTrees());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void Listed_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.Listed());
    }

    private static IntervalOverlapUseBenchmarks BuildHarness(int count)
    {
        var harness = new IntervalOverlapUseBenchmarks { Bookings = count };
        harness.Setup();

        return harness;
    }
}
