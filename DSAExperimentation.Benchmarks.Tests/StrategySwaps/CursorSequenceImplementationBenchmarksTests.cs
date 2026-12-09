using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for CursorSequenceImplementationBenchmarks: the session reaches somewhere, and every other cursor
// sequence reaches exactly as far as the two stacks do.
public sealed partial class CursorSequenceImplementationBenchmarksTests
{
    private const int FewSteps = 1_000;

    public static TheoryData<int> StepCounts { get; } = [1_000, 100_000];

    [Fact]
    public void TwoStacks_TheSession_ReachesSomewhere() => Assert.True(BuildHarness(FewSteps).TwoStacks() > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(FewSteps);
        var first = harness.TwoStacks();
        harness.Setup();

        Assert.Equal(first, harness.TwoStacks());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void Indexed_ReachesAsFarAsTheTwoStacks(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.TwoStacks(), harness.Indexed());
    }

    [Theory]
    [MemberData(nameof(StepCounts))]
    public void GapBuffer_ReachesAsFarAsTheTwoStacks(int steps)
    {
        var harness = BuildHarness(steps);

        Assert.Equal(harness.TwoStacks(), harness.GapBuffer());
    }

    private static CursorSequenceImplementationBenchmarks BuildHarness(int steps)
    {
        var harness = new CursorSequenceImplementationBenchmarks { Steps = steps };
        harness.Setup();

        return harness;
    }
}
