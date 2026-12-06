using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Sequences.Linked;

// The review's linked-structure change (the architecture review of 2026-12-04, its linked-structure
// discussion): the forward path of any linked configuration is a topology, so a graph engine can
// walk a linked list with no list-specific code. It declares the graph tier, not the tree tier. Each
// node's Next names one successor or none, but nothing stops a caller linking a node back into its own
// list - LeetCode's cycle problems do, and CycleDetection exists for them - and then the node the
// cycle re-enters has two predecessors and the path never ends. A tree walk keeps no visited set and
// would go round forever; a graph walk's guard reaches each node once. A list known to end, such as
// one DoublyLinkedList holds between its sentinels, is a path, but this witness is handed any node.
//
// This is the forward relation only. A doubly linked node's Previous and a random-pointer node's
// Random are different relations, each its own view if a consumer needs it, which is the review's
// point: the topology abstraction says which relation is exposed, not just which object is read.
/// <summary>A linked configuration's forward links, as a successor topology at the graph tier.</summary>
/// <typeparam name="TNode">The linked-list configuration.</typeparam>
/// <typeparam name="TValue">The value the node holds.</typeparam>
public readonly struct LinkedSuccessors<TNode, TValue>
    : ISuccessors<TNode, LinkedSuccessorsChildren<TNode, TValue>>
    where TNode : LinkedNode<TNode, TValue>
{
    /// <summary>Returns the node the given node's Next names, or no successor at the path's end.</summary>
    /// <param name="vertex">The node whose forward successor to return.</param>
    /// <returns>The view over the node's next node.</returns>
    public LinkedSuccessorsChildren<TNode, TValue> Successors(TNode vertex) => new(vertex.Next);
}
