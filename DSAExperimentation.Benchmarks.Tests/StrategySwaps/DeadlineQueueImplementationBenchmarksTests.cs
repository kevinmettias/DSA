using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for DeadlineQueueImplementationBenchmarks: on each horizon the baseline fires every timer exactly
// once, and every other arm fires them in the baseline's order.
public sealed partial class DeadlineQueueImplementationBenchmarksTests
{
    private const int Timers = 50_000;

    public static TheoryData<int> Horizons { get; } = new() { 16, 1_024 };

    [Theory]
    [MemberData(nameof(Horizons))]
    public void BinaryHeapFixed_FiresEveryTimerOnce(int horizon) =>
        Assert.Equal(Enumerable.Range(0, Timers), BuildHarness(horizon).BinaryHeapFixed().Order());

    [Theory]
    [MemberData(nameof(Horizons))]
    public void Setup_CalledAgain_RebuildsTheSameTimers(int horizon)
    {
        var harness = BuildHarness(horizon);
        var first = harness.BinaryHeapFixed();
        harness.Setup();

        Assert.Equal(first, harness.BinaryHeapFixed());
    }

    [Theory]
    [MemberData(nameof(Horizons))]
    public void PairingHeapEntries_FiresInTheBaselinesOrder(int horizon)
    {
        var harness = BuildHarness(horizon);

        Assert.Equal(harness.BinaryHeapFixed(), harness.PairingHeapEntries());
    }

    [Theory]
    [MemberData(nameof(Horizons))]
    public void SkewHeapEntries_FiresInTheBaselinesOrder(int horizon)
    {
        var harness = BuildHarness(horizon);

        Assert.Equal(harness.BinaryHeapFixed(), harness.SkewHeapEntries());
    }

    [Theory]
    [MemberData(nameof(Horizons))]
    public void BinomialHeapEntries_FiresInTheBaselinesOrder(int horizon)
    {
        var harness = BuildHarness(horizon);

        Assert.Equal(harness.BinaryHeapFixed(), harness.BinomialHeapEntries());
    }

    [Theory]
    [MemberData(nameof(Horizons))]
    public void BinaryHeapEntries_FiresInTheBaselinesOrder(int horizon)
    {
        var harness = BuildHarness(horizon);

        Assert.Equal(harness.BinaryHeapFixed(), harness.BinaryHeapEntries());
    }

    [Theory]
    [MemberData(nameof(Horizons))]
    public void Buckets_FiresInTheBaselinesOrder(int horizon)
    {
        var harness = BuildHarness(horizon);

        Assert.Equal(harness.BinaryHeapFixed(), harness.Buckets());
    }

    [Theory]
    [MemberData(nameof(Horizons))]
    public void ScannedList_FiresInTheBaselinesOrder(int horizon)
    {
        var harness = BuildHarness(horizon);

        Assert.Equal(harness.BinaryHeapFixed(), harness.ScannedList());
    }

    private static DeadlineQueueImplementationBenchmarks BuildHarness(int horizon)
    {
        var harness = new DeadlineQueueImplementationBenchmarks { Horizon = horizon };
        harness.Setup();

        return harness;
    }
}
