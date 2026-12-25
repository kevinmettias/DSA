namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// A linked heap's tree written out, so that two heaps built by different procedures can be said to have built the same tree
// and not merely to release the same elements.
//
// A missing child is a dot, so that a tree is determined by the text: without it, a node with one child
// on the left would read the same as one with its child on the right.
internal static class HeapShape
{
    // The tree below a node as (value left right), with a dot for each missing child.
    internal static string Of<TNode, TElement>(BinaryNode<TNode, TElement>? node)
        where TNode : BinaryNode<TNode, TElement> =>
        node is null ? "." : $"({node.Value} {Of(node.Left)} {Of(node.Right)})";
}
