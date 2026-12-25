using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The right-to-left binary tree workload holds one tree in every input form: the child arrays and the root are the
// representation forms', the positions interleave the arrays, and the labelled edges are exactly the present
// slots, left at position 0 and right at position 1.
public sealed partial class RightToLeftBinaryTreeWorkloadTests
{
    private const int NodeCount = 7;

    private const int SmallTree = 3;

    // The three-vertex chain of right children, as positions: 0 holds 1 on the right, 1 holds 2 on the right.
    private static readonly int[] SkewedPositions = [-1, 1, -1, 2, -1, -1];

    // The three-vertex complete tree, as labelled edges: 0 holds 1 at position 0 and 2 at position 1.
    private static readonly (int From, int To, int Position)[] BalancedEdges = [(0, 1, 0), (0, 2, 1)];

    private static readonly BinaryTreeForm<int> Form = BinaryTreeRepresentationForms.Build(BinaryTreeShape.Balanced, NodeCount);

    [Fact]
    public void Build_Left_IsTheRepresentationFormsLeftSlots() =>
        Assert.Equal(Enumerable.Range(0, NodeCount).Select(Form.LeftSlotOf), Balanced().Left);

    [Fact]
    public void Build_Right_IsTheRepresentationFormsRightSlots() =>
        Assert.Equal(Enumerable.Range(0, NodeCount).Select(Form.RightSlotOf), Balanced().Right);

    [Fact]
    public void Build_Root_IsTheRepresentationFormsRoot() => Assert.Equal(Form.Root, Balanced().Root);

    [Fact]
    public void Build_Positions_InterleaveLeftAndRight() =>
        Assert.Equal(SkewedPositions, RightToLeftBinaryTreeWorkload.Build(BinaryTreeShape.Skewed, SmallTree).Positions);

    [Fact]
    public void Build_Edges_AreThePresentSlotsAtTheirPositions() =>
        Assert.Equal(BalancedEdges, RightToLeftBinaryTreeWorkload.Build(BinaryTreeShape.Balanced, SmallTree).Edges);

    [Fact]
    public void Build_Values_AreTheLabels() => Assert.Equal(Enumerable.Range(0, NodeCount), Balanced().Values);

    [Fact]
    public void Build_Form_HoldsTheChildArrays() => Assert.Equal(Balanced().Left[0], Balanced().Form.LeftSlotOf(0));

    [Fact]
    public void VertexCount_IsTheNodeCount() => Assert.Equal(NodeCount, Balanced().VertexCount);

    private static RightToLeftBinaryTreeWorkload Balanced() => RightToLeftBinaryTreeWorkload.Build(BinaryTreeShape.Balanced, NodeCount);
}
