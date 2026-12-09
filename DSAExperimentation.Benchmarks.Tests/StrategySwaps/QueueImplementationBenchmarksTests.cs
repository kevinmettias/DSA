using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for QueueImplementationBenchmarks: every arm removes exactly what the direct baseline removes.
public sealed partial class QueueImplementationBenchmarksTests
{
    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void DirectOverQueue_RemovesOncePerRemovalStepWhileNonEmpty(int steps) =>
        Assert.True(BuildHarness(steps).DirectOverQueue().Count <= steps);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameScript()
    {
        var harness = BuildHarness(1_000);
        var first = harness.DirectOverQueue();
        harness.Setup();

        Assert.Equal(first, harness.DirectOverQueue());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void Circular_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.Circular());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void Linked_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.Linked());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void DequeAsQueueOverCircular_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.DequeAsQueueOverCircular());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void DequeAsQueueOverLinked_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.DequeAsQueueOverLinked());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void StackPairOverArrayStacks_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.StackPairOverArrayStacks());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void StackPairOverLinkedStacks_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.StackPairOverLinkedStacks());
    }

    public static TheoryData<int> DequeStepCounts { get; } = [1_000, 100_000];

    [Theory]
    [MemberData(nameof(DequeStepCounts))]
    public void DequeAsQueueOverTwoStacks_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.DequeAsQueueOverTwoStacks());
    }

    [Theory]
    [MemberData(nameof(DequeStepCounts))]
    public void DequeAsQueueOverBlocks_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.DequeAsQueueOverBlocks());
    }

    [Theory]
    [MemberData(nameof(DequeStepCounts))]
    public void DequeAsQueueOverShifting_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverQueue(), harness.DequeAsQueueOverShifting());
    }

    private static QueueImplementationBenchmarks BuildHarness(int steps)
    {
        var harness = new QueueImplementationBenchmarks { Steps = steps };
        harness.Setup();

        return harness;
    }
}
