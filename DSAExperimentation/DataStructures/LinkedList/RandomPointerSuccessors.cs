using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;
using DSAExperimentation.DataStructures.SinglyLinkedList;

namespace DSAExperimentation.DataStructures.LinkedList;

// The review's linked relations (the architecture review of 2026-12-04): a random-pointer list's
// graph is the forward path augmented with arbitrary reference edges. It declares only the graph
// tier, never a DAG or tree tier: two nodes' references may name one node, and a reference may close
// a cycle, so a walk over it needs the visited set or recursion check the weaker tier requires.
//
// The forward path alone stays LinkedSuccessors, which does declare the tree tier; a consumer that
// wants the plain list asks that view, and one that wants LC 138's shape asks this.
/// <summary>A random-pointer list's path plus reference edges, as a successor topology at the graph tier.</summary>
/// <typeparam name="TValue">The value the node holds.</typeparam>
public readonly struct RandomPointerSuccessors<TValue>
    : ISuccessors<RandomLinkedListNode<TValue>, RandomPointerChildren<TValue>>
{
    /// <summary>Returns the node's forward link and its arbitrary reference, each when present.</summary>
    /// <param name="vertex">The node whose successors to return.</param>
    /// <returns>The view over the node's edges.</returns>
    public RandomPointerChildren<TValue> Successors(RandomLinkedListNode<TValue> vertex) => new(vertex.Next, vertex.Random);
}
