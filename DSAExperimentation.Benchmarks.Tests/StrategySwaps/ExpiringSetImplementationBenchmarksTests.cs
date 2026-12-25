using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for ExpiringSetImplementationBenchmarks: on each lifetime the baseline answers one count per count
// command, none above the universe, and every other arm answers what the baseline does.
public sealed partial class ExpiringSetImplementationBenchmarksTests
{
    private const int KeyCount = 2_000;

    public static TheoryData<int> Lifetimes { get; } = new() { 8, 1_024 };

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void Dedicated_EveryCount_IsWithinTheUniverse(int timeToLive) =>
        Assert.All(BuildHarness(timeToLive).Dedicated(), count => Assert.InRange(count, 0, KeyCount));

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void Setup_CalledAgain_RebuildsTheSameScript(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);
        var first = harness.Dedicated();
        harness.Setup();

        Assert.Equal(first, harness.Dedicated());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void DeadlineCacheLives_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.DeadlineCacheLives());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void LivesInDeadlineHeap_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.LivesInDeadlineHeap());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void LivesInBuckets_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.LivesInBuckets());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void LivesInScannedDeadlines_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.LivesInScannedDeadlines());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void LivesInAvlTree_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.LivesInAvlTree());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void LivesInSkipList_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.LivesInSkipList());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void LivesInIndexedHeap_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.LivesInIndexedHeap());
    }

    [Theory]
    [MemberData(nameof(Lifetimes))]
    public void ScannedList_AnswersTheQueueOfLives(int timeToLive)
    {
        var harness = BuildHarness(timeToLive);

        Assert.Equal(harness.Dedicated(), harness.ScannedList());
    }

    private static ExpiringSetImplementationBenchmarks BuildHarness(int timeToLive)
    {
        var harness = new ExpiringSetImplementationBenchmarks { TimeToLive = timeToLive };
        harness.Setup();

        return harness;
    }
}
