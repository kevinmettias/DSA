using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for StackImplementationBenchmarks: every arm removes exactly what the direct baseline removes.
public sealed partial class StackImplementationBenchmarksTests
{
    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void DirectOverStack_RemovesOncePerRemovalStepWhileNonEmpty(int steps) =>
        Assert.True(BuildHarness(steps).DirectOverStack().Count <= steps);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameScript()
    {
        var harness = BuildHarness(1_000);
        var first = harness.DirectOverStack();
        harness.Setup();

        Assert.Equal(first, harness.DirectOverStack());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void Array_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.Array());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void Linked_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.Linked());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void DequeAsStackOverCircular_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.DequeAsStackOverCircular());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void DequeAsStackOverLinked_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.DequeAsStackOverLinked());
    }

    [Theory]
    [InlineData(1_000)]
    [InlineData(100_000)]
    public void Bounded_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.Bounded());
    }

    public static TheoryData<int> DequeStepCounts { get; } = [1_000, 100_000];

    [Theory]
    [MemberData(nameof(DequeStepCounts))]
    public void DequeAsStackOverTwoStacks_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.DequeAsStackOverTwoStacks());
    }

    [Theory]
    [MemberData(nameof(DequeStepCounts))]
    public void DequeAsStackOverBlocks_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.DequeAsStackOverBlocks());
    }

    [Theory]
    [MemberData(nameof(DequeStepCounts))]
    public void DequeAsStackOverShifting_AnswersTheDirectBaseline(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.DirectOverStack(), harness.DequeAsStackOverShifting());
    }

    private static StackImplementationBenchmarks BuildHarness(int steps)
    {
        var harness = new StackImplementationBenchmarks { Steps = steps };
        harness.Setup();

        return harness;
    }
}
