using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Sequences.Linked;

// The review's linked-structure change (the architecture review of 2026-12-04, its linked-structure
// discussion): a linked list is the bridge between sequences and graphs, and the topology contract
// should say which relation is exposed. The forward path is the relation every LinkedNode keeps, so
// this view exposes exactly one successor - the node's Next - and nothing about the configuration's
// extra links (a doubly linked node's Previous, a random-pointer node's Random).
/// <summary>A linked node's forward-path successors: the one node its Next names, or none at the end.</summary>
/// <typeparam name="TNode">The linked-list configuration.</typeparam>
/// <typeparam name="TValue">The value the node holds.</typeparam>
/// <param name="next">The node's next node, or null at the end of the path.</param>
public readonly struct LinkedSuccessorsChildren<TNode, TValue>(TNode? next) : IChildren<TNode>
    where TNode : LinkedNode<TNode, TValue>
{
    /// <summary>The path has at most one successor: the next node, when there is one.</summary>
    public int Count => next is null ? 0 : 1;

    /// <summary>Returns the next node, the path's only successor.</summary>
    /// <param name="index">The position, which must be 0.</param>
    /// <returns>The node's next node.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The view is empty, or <paramref name="index"/> is not 0.</exception>
    public TNode Get(int index) => index == 0 && next is not null
        ? next
        : throw new ArgumentOutOfRangeException(
            nameof(index), index, "A linked node's forward path has one successor at rank 0, or none at its end.");
}
