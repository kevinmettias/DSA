using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for IntervalOverlapImplementationBenchmarks: the calendar both accepts and refuses, and every
// other implementation answers exactly what the merged sorted array does.
public sealed partial class IntervalOverlapImplementationBenchmarksTests
{
    private const int SmallCount = 1_000;

    public static TheoryData<int> Counts { get; } = [1_000, 10_000];

    [Fact]
    public void Merged_TheCalendar_AcceptsSomeAndRefusesSome()
    {
        var accepted = BuildHarness(SmallCount).Merged();

        Assert.Equal((true, true), (accepted.Contains(true), accepted.Contains(false)));
    }

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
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
    public void Listed_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.Listed());
    }

    [Theory]
    [MemberData(nameof(Counts))]
    public void CoverageInDifferenceTrees_AnswersTheMergedSet(int count)
    {
        var harness = BuildHarness(count);

        Assert.Equal(harness.Merged(), harness.CoverageInDifferenceTrees());
    }

    private static IntervalOverlapImplementationBenchmarks BuildHarness(int count)
    {
        var harness = new IntervalOverlapImplementationBenchmarks { Bookings = count };
        harness.Setup();

        return harness;
    }
}
