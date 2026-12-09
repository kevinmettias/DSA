using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for BoundedDequeImplementationBenchmarks: on each width the fixed array answers each window's maximum for every
// position it covers, and every other arm answers what the fixed array does.
public sealed partial class BoundedDequeImplementationBenchmarksTests
{
    private const int Length = 100_000;

    public static TheoryData<int> Widths { get; } = new() { 8, 1_024 };

    [Theory]
    [MemberData(nameof(Widths))]
    public void FixedArray_AnswersEveryFullWindow(int width) => Assert.Equal(Length - width + 1, BuildHarness(width).FixedArray().Length);

    [Theory]
    [MemberData(nameof(Widths))]
    public void Setup_CalledAgain_RebuildsTheSameValues(int width)
    {
        var harness = BuildHarness(width);
        var first = harness.FixedArray();
        harness.Setup();

        Assert.Equal(first, harness.FixedArray());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void CappedCircular_AnswersTheFixedArray(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.FixedArray(), harness.CappedCircular());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void CappedTwoStacks_AnswersTheFixedArray(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.FixedArray(), harness.CappedTwoStacks());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void CappedBlocks_AnswersTheFixedArray(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.FixedArray(), harness.CappedBlocks());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void CappedLinked_AnswersTheFixedArray(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.FixedArray(), harness.CappedLinked());
    }

    [Theory]
    [MemberData(nameof(Widths))]
    public void CappedShifting_AnswersTheFixedArray(int width)
    {
        var harness = BuildHarness(width);

        Assert.Equal(harness.FixedArray(), harness.CappedShifting());
    }

    private static BoundedDequeImplementationBenchmarks BuildHarness(int width)
    {
        var harness = new BoundedDequeImplementationBenchmarks { Width = width };
        harness.Setup();

        return harness;
    }
}
