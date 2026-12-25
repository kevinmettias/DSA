namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The least and greatest node of a binary search tree (S4): the leftmost and the rightmost, whatever the
// tree's balance policy or node layout, since every node type here exposes its children through
// IBinaryChildLinks. The five ordered sets answer IOrderedSet's extremes through it.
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
}
