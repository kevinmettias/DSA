using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for CommonPrefixImplementationBenchmarks: under the periodic text some pair shares at least a
// period, and every other implementation answers exactly what the segment tree does.
public sealed partial class CommonPrefixImplementationBenchmarksTests
{
    private const int PeriodLength = 7;
    private const int SmallText = 1_000;

    public static TheoryData<TextShape, int> Workloads { get; } = new()
    {
        { TextShape.Random, 1_000 },
        { TextShape.Random, 10_000 },
        { TextShape.Periodic, 1_000 },
        { TextShape.Periodic, 10_000 },
    };

    public static TheoryData<int> Lengths { get; } = [1_000, 10_000];

    [Theory]
    [MemberData(nameof(Lengths))]
    public void SuffixArrayOverSegmentTree_UnderThePeriod_FindsALongSharedPrefix(int length) =>
        Assert.Contains(BuildHarness(TextShape.Periodic, length).SuffixArrayOverSegmentTree(), shared => shared >= PeriodLength);

    [Fact]
    public void Setup_CalledAgain_RebuildsTheSameWorkload()
    {
        var harness = BuildHarness(TextShape.Random, SmallText);
        var first = harness.SuffixArrayOverSegmentTree();
        harness.Setup();

        Assert.Equal(first, harness.SuffixArrayOverSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SuffixArrayOverBottomUpTree_AnswersTheSegmentTree(TextShape shape, int length)
    {
        var harness = BuildHarness(shape, length);

        Assert.Equal(harness.SuffixArrayOverSegmentTree(), harness.SuffixArrayOverBottomUpTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SuffixArrayOverSparseTable_AnswersTheSegmentTree(TextShape shape, int length)
    {
        var harness = BuildHarness(shape, length);

        Assert.Equal(harness.SuffixArrayOverSegmentTree(), harness.SuffixArrayOverSparseTable());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Hashed_AnswersTheSegmentTree(TextShape shape, int length)
    {
        var harness = BuildHarness(shape, length);

        Assert.Equal(harness.SuffixArrayOverSegmentTree(), harness.Hashed());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Direct_AnswersTheSegmentTree(TextShape shape, int length)
    {
        var harness = BuildHarness(shape, length);

        Assert.Equal(harness.SuffixArrayOverSegmentTree(), harness.Direct());
    }

    private static CommonPrefixImplementationBenchmarks BuildHarness(TextShape shape, int length)
    {
        var harness = new CommonPrefixImplementationBenchmarks { Shape = shape, Length = length };
        harness.Setup();

        return harness;
    }
}
