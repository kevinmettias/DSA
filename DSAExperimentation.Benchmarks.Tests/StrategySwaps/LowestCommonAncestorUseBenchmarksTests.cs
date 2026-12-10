using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for LowestCommonAncestorUseBenchmarks: prepared ahead, the hard-wired tour answers what the
// build-and-use class's does on the same tree and pairs, and every other arm answers what it does.
public sealed partial class LowestCommonAncestorUseBenchmarksTests
{
    public static TheoryData<RootedTreeShape, int> Workloads { get; } = new()
    {
        { RootedTreeShape.Random, 1_000 },
        { RootedTreeShape.Random, 10_000 },
        { RootedTreeShape.Chain, 1_000 },
        { RootedTreeShape.Chain, 10_000 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void PreOrderSegmentTree_AnswersTheBuildAndUseClass(RootedTreeShape shape, int nodes)
    {
        var buildAndUse = new LowestCommonAncestorBenchmarks { Shape = shape, Nodes = nodes };
        buildAndUse.Setup();

        Assert.Equal(buildAndUse.PreOrderSegmentTree(), BuildHarness(shape, nodes).PreOrderSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_AnswersTheSame(RootedTreeShape shape, int nodes)
    {
        var harness = BuildHarness(shape, nodes);
        var first = harness.PreOrderSegmentTree();
        harness.Setup();

        Assert.Equal(first, harness.PreOrderSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void TourOverRecursiveSegmentTree_AnswersTheBaseline(RootedTreeShape shape, int nodes)
    {
        var harness = BuildHarness(shape, nodes);

        Assert.Equal(harness.PreOrderSegmentTree(), harness.TourOverRecursiveSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void TourOverSparseTable_AnswersTheBaseline(RootedTreeShape shape, int nodes)
    {
        var harness = BuildHarness(shape, nodes);

        Assert.Equal(harness.PreOrderSegmentTree(), harness.TourOverSparseTable());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void TourOverBottomUpSegmentTree_AnswersTheBaseline(RootedTreeShape shape, int nodes)
    {
        var harness = BuildHarness(shape, nodes);

        Assert.Equal(harness.PreOrderSegmentTree(), harness.TourOverBottomUpSegmentTree());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void JumpPointers_AnswersTheBaseline(RootedTreeShape shape, int nodes)
    {
        var harness = BuildHarness(shape, nodes);

        Assert.Equal(harness.PreOrderSegmentTree(), harness.JumpPointers());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Climbing_AnswersTheBaseline(RootedTreeShape shape, int nodes)
    {
        var harness = BuildHarness(shape, nodes);

        Assert.Equal(harness.PreOrderSegmentTree(), harness.Climbing());
    }

    private static LowestCommonAncestorUseBenchmarks BuildHarness(RootedTreeShape shape, int nodes)
    {
        var harness = new LowestCommonAncestorUseBenchmarks { Shape = shape, Nodes = nodes };
        harness.Setup();

        return harness;
    }
}
