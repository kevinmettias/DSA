using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Reducing;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// Harness coverage for BinaryTreeRepresentationBenchmarks (P3.3-W1a): on each shape and size the
// dedicated tree's tree-tier arm - the baseline - answers the shape's known height and size, every
// other cell of the matrix answers exactly what that reference does, and the binary tier's two
// representations walk the same in-order sequence, the order no other tier can state.
public sealed partial class BinaryTreeRepresentationBenchmarksTests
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
    public void TreeTierOverDedicatedTree_AnswersTheShapesHeightAndSize(BinaryTreeShape shape, int nodeCount) =>
        Assert.Equal((ExpectedHeight(shape, nodeCount), nodeCount), BuildHarness(shape, nodeCount).TreeTierOverDedicatedTree());

    [Theory]
    [MemberData(nameof(Workloads))]
    public void EveryCell_AnswersTheDedicatedReference(BinaryTreeShape shape, int nodeCount)
    {
        var harness = BuildHarness(shape, nodeCount);
        var reference = harness.TreeTierOverDedicatedTree();

        Assert.All(OtherCells(harness), cell => Assert.Equal(reference, cell()));
    }

    [Theory]
    [MemberData(nameof(Workloads))]
    public void BinaryTier_FormAndDedicatedSlots_WalkTheSameInOrder(BinaryTreeShape shape, int nodeCount)
    {
        var form = BinaryTreeRepresentationForms.Build(shape, nodeCount);

        var overForm = Reduce.Binary<
            BinaryTreeFormSlotsSource<int>, int, BinaryTreeFormSlots<int>, InOrderSlotReduceOrder<int, BinaryTreeFormSlots<int>>,
            EnteredValues<int>, List<int>>(new BinaryTreeFormSlotsSource<int>(form), form.Root, []).Select(form.ValueAt);
        var overDedicated = Reduce.Binary<
            BinaryTreeSlotsSource<int>, BinaryTreeNode<int>, BinaryTreeSlots<int>,
            InOrderSlotReduceOrder<BinaryTreeNode<int>, BinaryTreeSlots<int>>,
            EnteredValues<BinaryTreeNode<int>>, List<BinaryTreeNode<int>>>(default, form.ToBinaryTreeNode(), []).Select(node => node.Value);

        Assert.Equal(overDedicated, overForm);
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

    // Every cell of the matrix but the reference, one arm each.
    private static Func<(int Height, int Size)>[] OtherCells(BinaryTreeRepresentationBenchmarks harness) =>
    [
        harness.GraphTierOverGraphForm,
        harness.GraphTierOverDagForm,
        harness.GraphTierOverTreeForm,
        harness.GraphTierOverTreeFormTrackedGuard,
        harness.GraphTierOverDedicatedTree,
        harness.DagTierOverDagForm,
        harness.DagTierOverTreeForm,
        harness.DagTierOverDedicatedTree,
        harness.TreeTierOverTreeForm,
        harness.BinaryTierOverFormSlots,
        harness.BinaryTierOverDedicatedSlots,
    ];

    private static BinaryTreeRepresentationBenchmarks BuildHarness(BinaryTreeShape shape, int nodeCount)
    {
        var harness = new BinaryTreeRepresentationBenchmarks { Shape = shape, NodeCount = nodeCount };
        harness.Setup();

        return harness;
    }

    private readonly struct EnteredValues<TVertex> : IReduceAlgebra<TVertex, List<TVertex>>
    {
        public static List<TVertex> Seed => [];

        public static List<TVertex> Enter(List<TVertex> state, TVertex node, int depth)
        {
            state.Add(node);
            return state;
        }
    }
}
