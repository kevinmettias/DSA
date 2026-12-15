using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for WindowAggregateImplementationBenchmarks: one maximum per full window, and every other
// implementation answers exactly what the monotonic deque does.
public sealed partial class WindowAggregateImplementationBenchmarksTests
{
    private const int Length = 100_000;
    private const int NarrowWidth = 8;

    public static TheoryData<int> Widths { get; } = [8, 1_024];

    [Fact]
    public void Monotonic_OneMaximumPerFullWindow() => Assert.Equal(Length - NarrowWidth + 1, BuildHarness(NarrowWidth).Monotonic().Length);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameSequence()
    {
        var harness = BuildHarness(NarrowWidth);
        var first = harness.Monotonic();
        harness.Setup();

        Assert.Equal(first, harness.Monotonic());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void TwoStacks_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.TwoStacks());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void HeapLazy_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.HeapLazy());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void Scanned_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.Scanned());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void MonotonicOverBoundedDeque_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.MonotonicOverBoundedDeque());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void MonotonicOverCappedCircular_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.MonotonicOverCappedCircular());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void MonotonicOverCappedLinked_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.MonotonicOverCappedLinked());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void MonotonicOverCappedStackTriple_AnswersTheMonotonicDeque(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.Monotonic(), harness.MonotonicOverCappedStackTriple());
    }

    private static WindowAggregateImplementationBenchmarks BuildHarness(int width)
    {
        var harness = new WindowAggregateImplementationBenchmarks { Width = width };
        harness.Setup();

        return harness;
    }
}
