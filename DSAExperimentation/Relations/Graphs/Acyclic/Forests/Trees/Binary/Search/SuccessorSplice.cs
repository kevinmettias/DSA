using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// Removal by the successor (program S, R6), shared by the policies that remove this way - the unbalanced tree and
// AVL, as BinarySearchTree and AvlTree each wrote it by hand. A node with one child is replaced by that child; a
// node with two takes the least value of its right subtree, whose own node is unlinked, and every node on that path
// is refreshed and handed to the policy's repair on the way up. The treap removes by merging instead.
internal static class SuccessorSplice
{
    internal static SearchTreeNode<TValue, TSummary>? Remove<TValue, TSummary, TRotator, TBalance>(
        SearchTreeNode<TValue, TSummary> node, TRotator rotator, TBalance balance)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>
        where TBalance : struct, ISearchTreeBalance
    {
        if (node.Left is null)
        {
            return node.Right;
        }

        if (node.Right is null)
        {
            return node.Left;
        }

        var (successor, remaining) = RemoveLeast(node.Right, rotator, balance);
        node.Right = remaining;
        node.Value = successor;
        rotator.Refresh(node);
        return balance.Repair(node, rotator);
    }

    // Unlinks a subtree's least node, handing its value back with the subtree that remains, each node on the way up
    // refreshed and repaired - AvlTree's RemoveMin.
    private static (TValue Least, SearchTreeNode<TValue, TSummary>? Remaining) RemoveLeast<TValue, TSummary, TRotator, TBalance>(
        SearchTreeNode<TValue, TSummary> node, TRotator rotator, TBalance balance)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>
        where TBalance : struct, ISearchTreeBalance
    {
        if (node.Left is null)
        {
            return (node.Value, node.Right);
        }

        var (least, remaining) = RemoveLeast(node.Left, rotator, balance);
        node.Left = remaining;
        rotator.Refresh(node);
        return (least, balance.Repair(node, rotator));
    }
}
