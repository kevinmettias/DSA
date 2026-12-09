using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for SlidingWindowLimiterBenchmarks: at each corner the ring both admits and refuses requests, and
// every log answers what the ring does.
public sealed partial class SlidingWindowLimiterBenchmarksTests
{
    public static TheoryData<LimiterShape> Shapes { get; } = new() { LimiterShape.ShortWindowLargeLimit, LimiterShape.LongWindowSmallLimit };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Ring_AdmitsSomeRequests(LimiterShape shape) => Assert.Contains(true, BuildHarness(shape).Ring());

    [Theory]
    [MemberData(nameof(Shapes))]
    public void Setup_CalledAgain_RebuildsTheSameStream(LimiterShape shape)
    {
        var harness = BuildHarness(shape);
        var first = harness.Ring();
        harness.Setup();

        Assert.Equal(first, harness.Ring());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void RunningTotalRing_AnswersTheRing(LimiterShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Ring(), harness.RunningTotalRing());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void LogInFixedArray_AnswersTheRing(LimiterShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Ring(), harness.LogInFixedArray());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void LogInBoundedDeque_AnswersTheRing(LimiterShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Ring(), harness.LogInBoundedDeque());
    }

    [Theory]
    [MemberData(nameof(Shapes))]
    public void LogInCappedLinkedQueue_AnswersTheRing(LimiterShape shape)
    {
        var harness = BuildHarness(shape);

        Assert.Equal(harness.Ring(), harness.LogInCappedLinkedQueue());
    }

    private static SlidingWindowLimiterBenchmarks BuildHarness(LimiterShape shape)
    {
        var harness = new SlidingWindowLimiterBenchmarks { Shape = shape };
        harness.Setup();

        return harness;
    }
}
