using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for CommonPrefixUseBenchmarks: built ahead, the segment tree answers what the build-and-use class's
// does on the same workload, and every other implementation answers what it does.
public sealed partial class CommonPrefixUseBenchmarksTests
{
    public static TheoryData<TextShape, int> Workloads { get; } = new()
    {
        { TextShape.Random, 1_000 },
        { TextShape.Periodic, 1_000 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SuffixArrayOverSegmentTree_AnswersTheBuildAndUseClass(TextShape shape, int length)
    {
        var buildAndUse = new CommonPrefixImplementationBenchmarks { Shape = shape, Length = length };
        buildAndUse.Setup();

        Assert.Equal(buildAndUse.SuffixArrayOverSegmentTree(), BuildHarness(shape, length).SuffixArrayOverSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_AnswersTheSame(TextShape shape, int length)
    {
        var harness = BuildHarness(shape, length);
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

    private static CommonPrefixUseBenchmarks BuildHarness(TextShape shape, int length)
    {
        var harness = new CommonPrefixUseBenchmarks { Shape = shape, Length = length };
        harness.Setup();

        return harness;
    }
}
