using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.SinglyLinkedList;

namespace DSAExperimentation.DataStructures.LinkedList;

// The review's linked-structure discussion (the architecture review of 2026-12-04) names the
// random-pointer list as "path augmented with arbitrary reference edges". This view exposes the two
// edges a node may have, forward first and the reference second, compacted over absence the way
// BinarySlots compacts its two digits: the relation is a sequence of present edges, not two fixed
// slots, because an algorithm over it asks for successors, not for a link by name.
//
// The two edges may name the same node when a random pointer points to the next node; that node is
// reported twice, as the two edges it is, which a walk carrying a visited set absorbs.
/// <summary>A random-pointer node's successors: its next node, then its arbitrary reference, when each is present.</summary>
/// <typeparam name="TValue">The value the node holds.</typeparam>
/// <param name="next">The node's forward link, or null at the end of the path.</param>
/// <param name="random">The node's arbitrary reference, or null when it names none.</param>
public readonly struct RandomPointerChildren<TValue>(RandomLinkedListNode<TValue>? next, RandomLinkedListNode<TValue>? random)
    : IChildren<RandomLinkedListNode<TValue>>
{
    /// <summary>How many of the two edges are present.</summary>
    public int Count => (next is null ? 0 : 1) + (random is null ? 0 : 1);

    /// <summary>Returns a present edge: the forward link at rank 0 when it exists, the reference after it.</summary>
    /// <param name="index">The rank, from 0 below <see cref="Count"/>.</param>
    /// <returns>The node that edge names.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The rank is at or past the present edge count.</exception>
    public RandomLinkedListNode<TValue> Get(int index) => (index, next, random) switch
    {
        (0, { } forward, _) => forward,
        (0, null, { } reference) => reference,
        (1, { } _, { } reference) => reference,
        _ => throw new ArgumentOutOfRangeException(
            nameof(index), index, "A random-pointer node has its forward link and its reference, each present or not."),
    };
}
