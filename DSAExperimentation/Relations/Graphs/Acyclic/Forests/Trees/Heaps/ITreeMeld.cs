namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

// All that tells one heap of linked nodes from another: what a node is, how two heap-ordered trees become one, and how what
// is left becomes one when a root leaves. The rest of the heap is written on these in MeldedTree.
//
// Merging is an instance member because a merge may keep something from one time to the next: a coin's state, or a list to
// put nodes in. A heap holds its own and never copies it.
/// <summary>How two heap-ordered trees are made into one.</summary>
/// <typeparam name="TNode">The node the trees are made of.</typeparam>
/// <typeparam name="TElement">The element a node holds.</typeparam>
public interface ITreeMeld<TNode, TElement>
    where TNode : class
{
    /// <summary>Makes a tree of one node.</summary>
    /// <param name="value">The element it holds.</param>
    /// <returns>The node.</returns>
    static abstract TNode NodeOf(TElement value);

    /// <summary>Reads the element a node holds.</summary>
    /// <param name="node">The node.</param>
    /// <returns>Its element.</returns>
    static abstract TElement ValueOf(TNode node);

    /// <summary>Makes one tree of two, using both up. On a tie the first one's root stays above.</summary>
    /// <param name="first">The root of the first tree, or null.</param>
    /// <param name="second">The root of the second tree, or null.</param>
    /// <returns>The root of the one tree, or null when neither held anything.</returns>
    TNode? Merge(TNode? first, TNode? second);

    /// <summary>Makes one tree of what stands below a root that leaves.</summary>
    /// <param name="root">The root.</param>
    /// <returns>The root of the rest, or null when it stood alone.</returns>
    TNode? WithoutRoot(TNode root);
}
