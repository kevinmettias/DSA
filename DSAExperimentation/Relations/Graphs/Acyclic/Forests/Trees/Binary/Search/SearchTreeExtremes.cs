namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The ends of a binary search tree (S4): the leftmost and the rightmost node, whatever the tree's balance policy or node
// layout, and the longest way down.
internal static class SearchTreeExtremes
{
    internal static TNode? Leftmost<TNode>(TNode? node)
        where TNode : class, IBinaryChildLinks<TNode>
    {
        while (node?.Left is { } left)
        {
            node = left;
        }

        return node;
    }

    internal static TNode? Rightmost<TNode>(TNode? node)
        where TNode : class, IBinaryChildLinks<TNode>
    {
        while (node?.Right is { } right)
        {
            node = right;
        }

        return node;
    }

    internal static bool TryLeast<TNode, TValue>(TNode? root, out TValue value)
        where TNode : BinaryNode<TNode, TValue> => TryRead(Leftmost(root), out value);

    internal static bool TryGreatest<TNode, TValue>(TNode? root, out TValue value)
        where TNode : BinaryNode<TNode, TValue> => TryRead(Rightmost(root), out value);

    // The longest path from the root to a leaf in nodes, by a walk: zero for an empty tree.
    internal static int HeightOf<TNode>(TNode? node)
        where TNode : class, IBinaryChildLinks<TNode> =>
        node is null ? 0 : 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    // The TryGet contract: the value means nothing when this returns false.
    private static bool TryRead<TNode, TValue>(TNode? node, out TValue value)
        where TNode : BinaryNode<TNode, TValue>
    {
        value = node is null ? default! : node.Value;
        return node is not null;
    }
}
