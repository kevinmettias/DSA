using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Sequences.Linked;

// The review's linked-structure change (the architecture review of 2026-12-04, its linked-structure
// discussion): the forward path of any linked configuration is a topology, so every graph, DAG and
// tree engine can walk a linked list with no list-specific code. It declares the tree tier because a
// path has unique ancestry: each node's Next names one successor, so no node is reachable along two
// different paths, and a tree walk needs neither a visited set nor a memo.
//
// This is the forward relation only. A doubly linked node's Previous and a random-pointer node's
// Random are different relations, each its own view if a consumer needs it, which is the review's
// point: the topology abstraction says which relation is exposed, not just which object is read.
/// <summary>A linked configuration's forward path, as a successor topology at the tree tier.</summary>
/// <typeparam name="TNode">The linked-list configuration.</typeparam>
/// <typeparam name="TValue">The value the node holds.</typeparam>
public readonly struct LinkedSuccessors<TNode, TValue>
    : ITreeSuccessors<TNode, LinkedSuccessorsChildren<TNode, TValue>>
    where TNode : LinkedNode<TNode, TValue>
{
    /// <summary>Returns the node the given node's Next names, or no successor at the path's end.</summary>
    /// <param name="vertex">The node whose forward successor to return.</param>
    /// <returns>The view over the node's next node.</returns>
    public LinkedSuccessorsChildren<TNode, TValue> Successors(TNode vertex) => new(vertex.Next);
}
