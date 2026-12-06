namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The review's search-tree discussion (the architecture review of 2026-12-04) asks for rotations as
// the shared primitive the balancing configurations reuse, rather than each balance policy rewriting
// them: a balanced order-statistic tree or a treap should not need an independent implementation of
// the same two moves. A rotation changes which node is the subtree's root while leaving the in-order
// sequence unchanged, so a configuration that later adds height, color, priority or subtree size
// states its invariant on top of these operations.
//
// The node keeps no parent link, so a rotation is expressed as a pure function over the subtree and
// returns the node that is now its root; a caller holding a parent slot assigns the result there.
// It is generic over the binary-link contract, so any node class with left and right links rotates -
// the plain binary node and a configuration's own node alike - which is the reuse level the review
// asks for.
/// <summary>The left and right rotations shared by every balancing binary-tree configuration.</summary>
public static class BinaryTreeRotations
{
    /// <summary>
    /// Rotates a subtree left: its right child becomes the subtree's root and the old root becomes that child's left child.
    /// </summary>
    /// <typeparam name="TNode">The node class, with left and right links.</typeparam>
    /// <param name="root">The subtree's root, which must have a right child.</param>
    /// <returns>The node that is now the subtree's root.</returns>
    /// <exception cref="ArgumentException"><paramref name="root"/> has no right child to rotate up.</exception>
    public static TNode RotateLeft<TNode>(TNode root)
        where TNode : class, IBinaryChildLinks<TNode>
    {
        if (root.Right is not { } pivot)
        {
            throw new ArgumentException("A left rotation needs a right child.", nameof(root));
        }

        root.Right = pivot.Left;
        pivot.Left = root;
        return pivot;
    }

    /// <summary>
    /// Rotates a subtree right: its left child becomes the subtree's root and the old root becomes that child's right child.
    /// </summary>
    /// <typeparam name="TNode">The node class, with left and right links.</typeparam>
    /// <param name="root">The subtree's root, which must have a left child.</param>
    /// <returns>The node that is now the subtree's root.</returns>
    /// <exception cref="ArgumentException"><paramref name="root"/> has no left child to rotate up.</exception>
    public static TNode RotateRight<TNode>(TNode root)
        where TNode : class, IBinaryChildLinks<TNode>
    {
        if (root.Left is not { } pivot)
        {
            throw new ArgumentException("A right rotation needs a left child.", nameof(root));
        }

        root.Left = pivot.Right;
        pivot.Right = root;
        return pivot;
    }
}
