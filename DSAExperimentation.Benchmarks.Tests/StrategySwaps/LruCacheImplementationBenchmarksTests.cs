using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for LruCacheImplementationBenchmarks: on each capacity the dedicated cache both hits and misses -
// the trace's hot set fits and its universe does not - and every other arm answers the hits the dedicated cache does.
public sealed partial class LruCacheImplementationBenchmarksTests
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
    public void LinkedPolicy_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.LinkedPolicy());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void StampsInAvlTree_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.StampsInAvlTree());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void StampsInTreap_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.StampsInTreap());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void StampsInSkipList_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.StampsInSkipList());
    }

    [Theory]
    [MemberData(nameof(Capacities))]
    public void ScannedArrays_AnswersTheDedicatedCache(int capacity)
    {
        var harness = BuildHarness(capacity);

        Assert.Equal(harness.Dedicated(), harness.ScannedArrays());
    }

    private static LruCacheImplementationBenchmarks BuildHarness(int capacity)
    {
        var harness = new LruCacheImplementationBenchmarks { Capacity = capacity };
        harness.Setup();

        return harness;
    }
}
