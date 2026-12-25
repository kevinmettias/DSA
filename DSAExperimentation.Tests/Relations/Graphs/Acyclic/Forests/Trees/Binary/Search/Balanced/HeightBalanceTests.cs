using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// AVL's balance as a policy (program S, R6), member by member on hand-shaped trees: a leaf's word is its height, a
// refresh puts a node one above its taller child, a repair rotates a chain leaning two levels to one side once, or
// twice when it bends inward, and leaves a balanced node; removal splices the successor.
public sealed partial class HeightBalanceTests
{
    private static readonly SearchTreeRotator<int, int, HeightBalance, SubtreeSize<int>> Rotator = new(default);
    private static readonly NodeBuilder<HeightBalance> Tree = new(Rotator);

    [Fact]
    public void Fresh_IsALeafsHeight() => Assert.Equal(1, default(HeightBalance).Fresh());

    [Fact]
    public void RefreshWord_PutsTheNodeOneAboveItsTallerChild()
    {
        var node = Tree.Join(Tree.Join(Tree.Leaf(1), 2, null), 3, Tree.Leaf(4));
        node.Balance = 0;

        default(HeightBalance).RefreshWord(node);

        Assert.Equal(3, node.Balance);
    }

    [Fact]
    public void Repair_ALeftLeftChain_RotatesOnceAboutTheMiddle()
    {
        var root = default(HeightBalance).Repair(Tree.Join(Tree.Join(Tree.Leaf(1), 2, null), 3, null), Rotator);

        Assert.Equal([1, 2, 3], ComposedTreeFixtures.InOrder(root));
        Assert.Equal((2, 2, 3), (root.Value, root.Balance, root.Summary));
    }

    [Fact]
    public void Repair_ALeftRightChain_RotatesTwiceAboutTheMiddle()
    {
        var root = default(HeightBalance).Repair(Tree.Join(Tree.Join(null, 1, Tree.Leaf(2)), 3, null), Rotator);

        Assert.Equal([1, 2, 3], ComposedTreeFixtures.InOrder(root));
        Assert.Equal((2, 2, 3), (root.Value, root.Balance, root.Summary));
    }

    [Fact]
    public void Repair_ABalancedNode_LeavesIt()
    {
        var node = Tree.Join(Tree.Leaf(1), 2, null);

        Assert.Same(node, default(HeightBalance).Repair(node, Rotator));
    }

    [Fact]
    public void Remove_ANodeWithTwoChildren_SplicesItsSuccessor()
    {
        var root = default(HeightBalance).Remove(Tree.Join(Tree.Leaf(1), 2, Tree.Leaf(3)), Rotator);

        Assert.NotNull(root);
        Assert.Equal([1, 3], ComposedTreeFixtures.InOrder(root));
        Assert.Equal((3, 2, 2), (root.Value, root.Balance, root.Summary));
    }
}
