namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// A linked heap's tree written out, so that two heaps built by different procedures can be said to have
// built the same tree and not merely to release the same elements (Program Y, proof D). Each heap's nodes
// are its own private class, so the reader is told how to open one rather than being given a contract
// they all implement: the heaps that compose a shared merge state such a contract, and the ones that
// carry their own merge would have to read the folder that holds it, which is a family reading back the
// family that reads it.
//
// A missing child is a dot, so that a tree is determined by the text: without it, a node with one child
// on the left would read the same as one with its child on the right.
internal static class HeapShape
{
    // The tree below a node as (value left right), with a dot for each missing child.
    internal static string Of<TNode>(TNode? node, Func<TNode, (TNode? Left, TNode? Right, object? Value)> open)
        where TNode : class
    {
        ArgumentNullException.ThrowIfNull(open);

        if (node is null)
        {
            return ".";
        }

        var (left, right, value) = open(node);

        return $"({value} {Of(left, open)} {Of(right, open)})";
    }
}
