using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for BoundedQueueImplementationBenchmarks: on each window the fixed array answers the moving average for every
// position it covers, and every other arm answers what the fixed array does.
public sealed partial class BoundedQueueImplementationBenchmarksTests
{
    private const int StreamLength = 100_000;

    public static TheoryData<int> Windows { get; } = new() { 8, 1_024 };

    [Theory]
    [MemberData(nameof(Windows))]
    public void FixedArray_AnswersEveryValue(int window) => Assert.Equal(StreamLength, BuildHarness(window).FixedArray().Length);

    [Theory]
    [MemberData(nameof(Windows))]
    public void Setup_CalledAgain_RebuildsTheSameValues(int window)
    {
        var harness = BuildHarness(window);
        var first = harness.FixedArray();
        harness.Setup();

        Assert.Equal(first, harness.FixedArray());
    }

    [Theory]
    [MemberData(nameof(Windows))]
    public void FixedArrayDeque_AnswersTheFixedArray(int window)
    {
        var harness = BuildHarness(window);

        Assert.Equal(harness.FixedArray(), harness.FixedArrayDeque());
    }

    [Theory]
    [MemberData(nameof(Windows))]
    public void CappedCircular_AnswersTheFixedArray(int window)
    {
        var harness = BuildHarness(window);

        Assert.Equal(harness.FixedArray(), harness.CappedCircular());
    }

    [Theory]
    [MemberData(nameof(Windows))]
    public void CappedLinked_AnswersTheFixedArray(int window)
    {
        var harness = BuildHarness(window);

        Assert.Equal(harness.FixedArray(), harness.CappedLinked());
    }

    [Theory]
    [MemberData(nameof(Windows))]
    public void CappedTwoStacks_AnswersTheFixedArray(int window)
    {
        var harness = BuildHarness(window);

        Assert.Equal(harness.FixedArray(), harness.CappedTwoStacks());
    }

    private static BoundedQueueImplementationBenchmarks BuildHarness(int window)
    {
        var harness = new BoundedQueueImplementationBenchmarks { Window = window };
        harness.Setup();

        return harness;
    }
}
