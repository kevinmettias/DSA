using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for RightToLeftBinaryTreeConstructionBenchmarks: on each shape and size the setup holds the
// workload's root, vertex 0 for both shapes, and every arm, built from its own input form, finds it.
public sealed partial class RightToLeftBinaryTreeConstructionBenchmarksTests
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
    public void Setup_TheWorkloadsRoot_IsVertexZero(BinaryTreeShape shape, int nodeCount) =>
        Assert.Equal(0, RightToLeftBinaryTreeWorkload.Build(shape, nodeCount).Root);

    [Theory]
    [MemberData(nameof(Workloads))]
    public void Dedicated_FindsVertexZeroAsTheRoot(BinaryTreeShape shape, int nodeCount) => Assert.Equal(0, BuildHarness(shape, nodeCount).Dedicated());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void BoundedTree_FindsVertexZeroAsTheRoot(BinaryTreeShape shape, int nodeCount) => Assert.Equal(0, BuildHarness(shape, nodeCount).BoundedTree());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void PositionalDagConfigured_FindsVertexZeroAsTheRoot(BinaryTreeShape shape, int nodeCount) => Assert.Equal(0, BuildHarness(shape, nodeCount).PositionalDagConfigured());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void PositionalGraphConfigured_FindsVertexZeroAsTheRoot(BinaryTreeShape shape, int nodeCount) => Assert.Equal(0, BuildHarness(shape, nodeCount).PositionalGraphConfigured());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SlotTreeOverForm_FindsVertexZeroAsTheRoot(BinaryTreeShape shape, int nodeCount) => Assert.Equal(0, BuildHarness(shape, nodeCount).SlotTreeOverForm());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void SlotTreeOverLinkedNodes_FindsVertexZeroAsTheRoot(BinaryTreeShape shape, int nodeCount) => Assert.Equal(0, BuildHarness(shape, nodeCount).SlotTreeOverLinkedNodes());

    private static RightToLeftBinaryTreeConstructionBenchmarks BuildHarness(BinaryTreeShape shape, int nodeCount)
    {
        var harness = new RightToLeftBinaryTreeConstructionBenchmarks { Shape = shape, NodeCount = nodeCount };
        harness.Setup();

        return harness;
    }
}
