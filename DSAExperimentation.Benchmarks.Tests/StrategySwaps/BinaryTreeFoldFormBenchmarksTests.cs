using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for BinaryTreeFoldFormBenchmarks (P3.3-W1b): on each shape and size the
// hand-written recursion - the reference and baseline - answers the shape's known height and size,
// and every fold form answers exactly what it does.
public sealed partial class BinaryTreeFoldFormBenchmarksTests
{
    public static TheoryData<BinaryTreeShape, int> Workloads { get; } = new()
    {
        { BinaryTreeShape.Balanced, 500 },
        { BinaryTreeShape.Balanced, 1_000 },
        { BinaryTreeShape.Skewed, 500 },
        { BinaryTreeShape.Skewed, 1_000 },
    };

    [Theory]
    [MemberData(nameof(Workloads))]
    public void HandWrittenRecursion_AnswersTheShapesHeightAndSize(BinaryTreeShape shape, int nodeCount) =>
        Assert.Equal((ExpectedHeight(shape, nodeCount), nodeCount), BuildHarness(shape, nodeCount).HandWrittenRecursion());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void EveryFoldForm_AnswersTheHandWrittenRecursion(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);
        var reference = harness.HandWrittenRecursion();

        Assert.All(FoldForms(harness), form => Assert.Equal(reference, form()));
    }

    // The balanced tree is complete, so its height in vertices is floor(log2 n) + 1; the skewed chain's
    // is its length.
    private static int ExpectedHeight(BinaryTreeShape shape, int nodeCount)
    {
        if (shape == BinaryTreeShape.Skewed)
        {
            return nodeCount;
        }

        return int.Log2(nodeCount) + 1;
    }

    private static Func<(int Height, int Size)>[] FoldForms(BinaryTreeFoldFormBenchmarks harness) =>
    [
        harness.MaterializedProjections,
        harness.ProjectedChildViews,
        harness.IncrementalCombination,
        harness.BinaryFoldOverSlots,
        harness.HandFusedProduct,
        harness.WrittenOutForTwoSlots,
        harness.WrittenOutInFull,
    ];

    private static BinaryTreeFoldFormBenchmarks BuildHarness(BinaryTreeShape shape, int nodeCount)
    {
        var harness = new BinaryTreeFoldFormBenchmarks { Shape = shape, NodeCount = nodeCount };
        harness.Setup();

        return harness;
    }
}
