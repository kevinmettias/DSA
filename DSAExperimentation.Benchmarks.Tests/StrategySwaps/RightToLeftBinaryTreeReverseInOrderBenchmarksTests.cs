using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RightToLeftBinaryTreeReverseInOrderBenchmarks: on each shape and size the setup's tree gives
// the problem-minimal baseline the shape's known reverse in-order, and every arm of IRightToLeftBinaryTree answers
// what the baseline does.
public sealed partial class RightToLeftBinaryTreeReverseInOrderBenchmarksTests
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
    public void HandWrittenOverArrays_OverTheTreeSetupBuilds_AnswersTheShapesReverseInOrder(BinaryTreeShape shape, int nodeCount) =>
        Assert.Equal(ExpectedReverseInOrder(shape, nodeCount), BuildHarness(shape, nodeCount).HandWrittenOverArrays());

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

    // The skewed chain of right children reads backwards. The balanced tree is complete in array order, so its
    // reverse in-order is the recursion over the right child, the vertex and the left child, shallow there.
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

    private static List<int> ExpectedReverseInOrder(BinaryTreeShape shape, int nodeCount)
    {
        if (shape == BinaryTreeShape.Skewed)
        {
            return [.. Enumerable.Range(0, nodeCount).Reverse()];
        }

        return CompleteReverseInOrder(0, nodeCount);
    }

    private static List<int> CompleteReverseInOrder(int vertex, int nodeCount)
    {
        if (vertex >= nodeCount)
        {
            return [];
        }

        var leftChild = (AlgorithmConstants.BranchingFactor * vertex) + 1;

        return [.. CompleteReverseInOrder(leftChild + 1, nodeCount), vertex, .. CompleteReverseInOrder(leftChild, nodeCount)];
    }

    private static RightToLeftBinaryTreeReverseInOrderBenchmarks BuildHarness(BinaryTreeShape shape, int nodeCount)
    {
        var harness = new RightToLeftBinaryTreeReverseInOrderBenchmarks { Shape = shape, NodeCount = nodeCount };
        harness.Setup();

        return harness;
    }
}
