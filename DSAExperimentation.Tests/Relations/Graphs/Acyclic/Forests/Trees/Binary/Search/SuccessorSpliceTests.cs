using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// Removal by the successor (program S, R6): a node with two children takes the least value of its right subtree,
// found below that subtree's own left spine, and the size of every node on the path stays exact.
public sealed partial class SuccessorSpliceTests
{
    private static readonly SearchTreeRotator<int, int, NoBalance, SubtreeSize<int>> Rotator = new(default);
    private static readonly NodeBuilder<NoBalance> Tree = new(Rotator);

    [Fact]
    public void Remove_ANodeWithTwoChildren_TakesTheLeastOfItsRightSubtree()
    {
        var node = Tree.Join(Tree.Leaf(1), 2, Tree.Join(Tree.Join(Tree.Leaf(3), 4, null), 5, Tree.Leaf(6)));

        var root = SuccessorSplice.Remove(node, Rotator, default(NoBalance));

        Assert.NotNull(root);
        Assert.Equal([1, 3, 4, 5, 6], ComposedTreeFixtures.InOrder(root));
        Assert.Equal([5, 1, 3, 1, 1], SizesInPreOrder(root));
    }

    // Each node's size summary, root first, so a removal's path can be checked as one list.
    private static List<int> SizesInPreOrder(SearchTreeNode<int, int>? node)
    {
        if (node is null)
        {
            return [];
        }

        return [node.Summary, .. SizesInPreOrder(node.Left), .. SizesInPreOrder(node.Right)];
    }
}
