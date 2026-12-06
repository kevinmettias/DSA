using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Sequences.Linked;

// The review's linked-structure discussion (the architecture review of 2026-12-04) says a doubly
// linked list keeps two relations, and the topology abstraction should say which one is exposed:
// `LinkedSuccessors` exposes `Next`, and this exposes `Previous` - the same path, walked the other
// way, and an algorithm that walks a relation needs no doubly linked node's other link. It declares the
// graph tier for LinkedSuccessors' reason: each node names one predecessor or none, but a caller can
// link a node's Previous back into its own list, and a tree walk over that cycle never ends.
//
// The children view is the forward relation's own, LinkedSuccessorsChildren: what varies between the
// two relations is only which link the witness reads, not how one-or-none is presented.
/// <summary>A doubly linked configuration's reverse links, as a successor topology at the graph tier.</summary>
/// <typeparam name="TValue">The value the node holds.</typeparam>
public readonly struct DoublyLinkedPredecessors<TValue>
    : ISuccessors<DoublyLinkedListNode<TValue>, LinkedSuccessorsChildren<DoublyLinkedListNode<TValue>, TValue>>
{
    /// <summary>Returns the node the given node's Previous names, or no successor at the list's head.</summary>
    /// <param name="vertex">The node whose predecessor to return.</param>
    /// <returns>The view over the node's previous node.</returns>
    public LinkedSuccessorsChildren<DoublyLinkedListNode<TValue>, TValue> Successors(DoublyLinkedListNode<TValue> vertex) =>
        new(vertex.Previous);
}
