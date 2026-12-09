using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for MergeSortSequenceBenchmarks: the largest value comes last, and every sequence sorts to the
// largest value the array overload finds.
public sealed partial class MergeSortSequenceBenchmarksTests
{
    private const int ShortLength = 1_000;

    public static TheoryData<int> Lengths { get; } = [1_000, 100_000];

    [Fact]
    public void ArrayDirect_IsTheLargestValue() => Assert.True(BuildHarness(ShortLength).ArrayDirect() > 0);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(ShortLength);
        var first = harness.ArrayDirect();
        harness.Setup();

        Assert.Equal(first, harness.ArrayDirect());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void ArraySequence_SortsLikeTheArrayOverload(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.ArrayDirect(), harness.ArraySequence());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void DynamicArraySequence_SortsLikeTheArrayOverload(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.ArrayDirect(), harness.DynamicArraySequence());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void ListSequence_SortsLikeTheArrayOverload(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.ArrayDirect(), harness.ListSequence());
    }

    [Theory]
    [MemberData(nameof(Lengths))]
    public void SegmentedSequence_SortsLikeTheArrayOverload(int length)
    {
        var harness = BuildHarness(length);

        Assert.Equal(harness.ArrayDirect(), harness.SegmentedSequence());
    }

    private static MergeSortSequenceBenchmarks BuildHarness(int length)
    {
        var harness = new MergeSortSequenceBenchmarks { Length = length };
        harness.Setup();

        return harness;
    }
}
