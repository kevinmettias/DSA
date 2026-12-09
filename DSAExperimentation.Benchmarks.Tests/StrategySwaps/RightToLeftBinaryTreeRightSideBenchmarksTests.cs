using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RightToLeftBinaryTreeRightSideBenchmarks: on each shape and size the setup's tree gives the
// problem-minimal baseline the shape's known right side, and every arm of IRightToLeftBinaryTree answers what the
// baseline does.
public sealed partial class RightToLeftBinaryTreeRightSideBenchmarksTests
{
    public static TheoryData<BinaryTreeShape, int> Workloads { get; } = new()
    {
        { BinaryTreeShape.Balanced, 1_000 },
        { BinaryTreeShape.Balanced, 100_000 },
        { BinaryTreeShape.Skewed, 1_000 },
        { BinaryTreeShape.Skewed, 100_000 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void HandWrittenOverArrays_OverTheTreeSetupBuilds_AnswersTheShapesRightSide(BinaryTreeShape shape, int nodeCount) =>
        Assert.Equal(ExpectedRightSide(shape, nodeCount), BuildHarness(shape, nodeCount).HandWrittenOverArrays());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Setup_CalledAgain_RebuildsTheSameTree(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);
        var first = harness.HandWrittenOverArrays();
        harness.Setup();

        Assert.Equal(first, harness.HandWrittenOverArrays());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Dedicated_AnswersTheHandWrittenBaseline(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);

        Assert.Equal(harness.HandWrittenOverArrays(), harness.Dedicated());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void BoundedTreeConfigured_AnswersTheHandWrittenBaseline(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);

        Assert.Equal(harness.HandWrittenOverArrays(), harness.BoundedTreeConfigured());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void PositionalDagConfigured_AnswersTheHandWrittenBaseline(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);

        Assert.Equal(harness.HandWrittenOverArrays(), harness.PositionalDagConfigured());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void PositionalGraphConfigured_AnswersTheHandWrittenBaseline(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);

        Assert.Equal(harness.HandWrittenOverArrays(), harness.PositionalGraphConfigured());
    }

    // The skewed chain has one vertex per level. The balanced tree is complete in array order: a level starting at
    // vertex f holds f to 2f, so its rightmost vertex is 2f, or the last vertex on a level the count cuts short,
    // and the next level starts at 2f + 1.
    [Theory]
    [MemberData(nameof(Workloads))]
    public void SlotTreeOverForm_AnswersTheHandWrittenBaseline(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);

        Assert.Equal(harness.HandWrittenOverArrays(), harness.SlotTreeOverForm());
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SlotTreeOverLinkedNodes_AnswersTheHandWrittenBaseline(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);

        Assert.Equal(harness.HandWrittenOverArrays(), harness.SlotTreeOverLinkedNodes());
    }

    private static List<int> ExpectedRightSide(BinaryTreeShape shape, int nodeCount)
    {
        if (shape == BinaryTreeShape.Skewed)
        {
            return [.. Enumerable.Range(0, nodeCount)];
        }

        var side = new List<int>();

        for (var first = 0; first < nodeCount; first = (AlgorithmConstants.BranchingFactor * first) + 1)
        {
            side.Add(Math.Min(AlgorithmConstants.BranchingFactor * first, nodeCount - 1));
        }

        return side;
    }

    private static RightToLeftBinaryTreeRightSideBenchmarks BuildHarness(BinaryTreeShape shape, int nodeCount)
    {
        var harness = new RightToLeftBinaryTreeRightSideBenchmarks { Shape = shape, NodeCount = nodeCount };
        harness.Setup();

        return harness;
    }
}
