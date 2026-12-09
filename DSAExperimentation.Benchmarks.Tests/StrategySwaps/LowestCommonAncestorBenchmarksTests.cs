using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for LowestCommonAncestorBenchmarks: on each shape and size the baseline's distances never exceed the
// longest path a tree of that many nodes can hold, one less than the count, and every other arm answers what the
// baseline does.
public sealed partial class LowestCommonAncestorBenchmarksTests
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
    public void PreOrderSegmentTree_EveryDistance_IsAtMostTheLongestPath(RootedTreeShape shape, int nodes) =>
        Assert.All(BuildHarness(shape, nodes).PreOrderSegmentTree(), distance => Assert.InRange(distance, 0, nodes - 1));

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_RebuildsTheSameTreeAndPairs(RootedTreeShape shape, int nodes)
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

    private static LowestCommonAncestorBenchmarks BuildHarness(RootedTreeShape shape, int nodes)
    {
        var harness = new LowestCommonAncestorBenchmarks { Shape = shape, Nodes = nodes };
        harness.Setup();

        return harness;
    }
}
