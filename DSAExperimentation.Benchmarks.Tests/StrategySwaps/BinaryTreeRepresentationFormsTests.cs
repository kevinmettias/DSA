using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The representation experiment's one form per shape: the balanced tree in array order and the
// right-leaning chain, each node holding its own index.
public sealed partial class BinaryTreeRepresentationFormsTests
{
    private const int NodeCount = 7;

    [Fact]
    public void Build_Balanced_PutsNodeIsChildrenAtTwoIPlusOneAndTwoIPlusTwo()
    {
        var form = BinaryTreeRepresentationForms.Build(BinaryTreeShape.Balanced, NodeCount);

        Assert.Equal(0, form.Root);
        Assert.Equal((5, 6), (form.LeftSlotOf(2), form.RightSlotOf(2)));
        Assert.Equal((BinaryTreeForm<int>.Absent, BinaryTreeForm<int>.Absent), (form.LeftSlotOf(3), form.RightSlotOf(3)));
    }

    [Fact]
    public void Build_Skewed_ChainsEachNodeToTheNextAsItsRightChild()
    {
        var form = BinaryTreeRepresentationForms.Build(BinaryTreeShape.Skewed, NodeCount);

        Assert.All(Enumerable.Range(0, NodeCount - 1), node =>
        {
            Assert.Equal(BinaryTreeForm<int>.Absent, form.LeftSlotOf(node));
            Assert.Equal(node + 1, form.RightSlotOf(node));
        });
        Assert.Equal(BinaryTreeForm<int>.Absent, form.RightSlotOf(NodeCount - 1));
    }
}
