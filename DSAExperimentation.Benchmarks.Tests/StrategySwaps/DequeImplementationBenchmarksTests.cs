using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for DequeImplementationBenchmarks: the script pops something, and every other deque takes exactly
// what the circular buffer takes, in order.
public sealed partial class DequeImplementationBenchmarksTests
{
    private const int FewSteps = 1_000;

    public static TheoryData<int> StepCounts { get; } = [1_000, 100_000];

    [Fact]
    public void Circular_TheScript_TakesSomething() => Assert.NotEmpty(BuildHarness(FewSteps).Circular());

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameScript()
    {
        var harness = BuildHarness(FewSteps);
        var first = harness.Circular();
        harness.Setup();

        Assert.Equal(first, harness.Circular());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void Linked_TakesWhatTheCircularBufferTakes(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.Circular(), harness.Linked());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void TwoStacks_TakesWhatTheCircularBufferTakes(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.Circular(), harness.TwoStacks());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void Blocks_TakesWhatTheCircularBufferTakes(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.Circular(), harness.Blocks());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void Shifting_TakesWhatTheCircularBufferTakes(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.Circular(), harness.Shifting());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void StackTriple_TakesWhatTheCircularBufferTakes(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.Circular(), harness.StackTriple());
    }

    private static DequeImplementationBenchmarks BuildHarness(int steps)
    {
        var harness = new DequeImplementationBenchmarks { Steps = steps };
        harness.Setup();

        return harness;
    }
}
