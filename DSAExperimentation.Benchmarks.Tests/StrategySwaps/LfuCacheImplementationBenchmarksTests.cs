using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for LfuCacheImplementationBenchmarks: on each capacity the dedicated cache both hits and misses, and
// every other arm answers the hits the dedicated cache does.
public sealed partial class LfuCacheImplementationBenchmarksTests
{
    private const int Requests = 50_000;

    public static TheoryData<int> Capacities { get; } = new() { 16, 1_024 };

    [Theory]
    [MemberData(nameof(Capacities))]
    public void Dedicated_BothHitsAndMisses(int capacity) => Assert.InRange(BuildHarness(capacity).Dedicated(), 1, Requests - 1);

    [Theory]
    [MemberData(nameof(Capacities))]
    public void Setup_CalledAgain_RebuildsTheSameTrace(int capacity)
    {
        var harness = BuildHarness(capacity);
        var first = harness.Dedicated();
        harness.Setup();

        Assert.Equal(first, harness.Dedicated());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void BucketPolicy_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.BucketPolicy());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void RanksInAvlTree_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.RanksInAvlTree());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void RanksInSkipList_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.RanksInSkipList());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void ScannedArrays_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.ScannedArrays());
    }

    private static LfuCacheImplementationBenchmarks BuildHarness(int capacity)
    {
        var harness = new LfuCacheImplementationBenchmarks { Capacity = capacity };
        harness.Setup();

        return harness;
    }
}
