using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The ways down a search tree. Each goes from the root to one child after another and asks a node nothing but its value, its
// children and, for the two that work by rank, how many values are below it. How the tree is balanced and what else a node
// carries make no difference, so the dedicated trees and the composed one all come through here.
/// <summary>The searches that follow one path down a binary search tree.</summary>
internal static class SearchTreeDescent
{
    // The node holding a value the comparer finds equal, or null.
    public static TNode? Find<TNode, TValue, TComparer>(TNode? root, TValue value, TComparer comparer)
        where TNode : BinaryNode<TNode, TValue>
        where TComparer : IComparer<TValue>
    {
        var node = root;

        while (node is not null)
        {
            var order = comparer.Compare(value, node.Value);

            if (order == 0)
            {
                return node;
            }

            node = order < 0 ? node.Left : node.Right;
        }

        return null;
    }

    // The node with this many values before it. The counts describe the tree when the rank is one of a value it holds, so
    // the way down cannot end before it is found; counts that do not are refused.
    public static TNode AtRank<TNode, TValue, TCount>(TNode? root, int rank)
        where TNode : BinaryNode<TNode, TValue>
        where TCount : struct, ISubtreeCount<TNode>
    {
        var node = root;

        while (node is not null)
        {
            var before = TCount.CountOf(node.Left);

            if (rank == before)
            {
                return node;
            }

            if (rank < before)
            {
                node = node.Left;
            }
            else
            {
                rank -= before + 1;
                node = node.Right;
            }
        }

        throw new InvalidOperationException("The counts disagree with the tree's shape.");
    }

    // How many of the tree's values the comparer places before this one.
    public static int RankOf<TNode, TValue, TComparer, TCount>(TNode? root, TValue value, TComparer comparer)
        where TNode : BinaryNode<TNode, TValue>
        where TComparer : IComparer<TValue>
        where TCount : struct, ISubtreeCount<TNode>
    {
        var rank = 0;
        var node = root;

        while (node is not null)
        {
            if (comparer.Compare(value, node.Value) <= 0)
            {
                node = node.Left;
                continue;
            }

            rank += TCount.CountOf(node.Left) + 1;
            node = node.Right;
        }

        return rank;
    }
}
