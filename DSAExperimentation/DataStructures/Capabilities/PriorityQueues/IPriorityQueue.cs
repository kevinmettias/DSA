using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// The review's heap family (the architecture review of 2026-12-04, its heap discussion) starts
// from the abstract type: a priority queue yields its highest-priority element first and does not
// say how that priority is maintained. The heap is one implementation of this relation; a second
// representation can satisfy the same laws without the caller learning which store it got.
//
// The priority direction is part of the contract's type, not left to each implementation: the review
// asks that "the comparison semantics … be fixed before two implementations can be considered
// behaviorally equivalent", so two queues are the same priority queue only when they rank by the
// same TOrder, and a min-queue cannot stand in for a max-queue - the compiler refuses it. Tie-breaking
// is a separate dimension the contract does not fix: elements of equal priority leave in an order
// each implementation chooses, so two witnesses agree on the priorities they release, not on which of
// two equal elements leaves first.
//
// TryPeek/TryPop are the absence form for the same reason the endpoint capabilities use them: an
// empty priority queue is state a caller cannot always know in advance.
/// <summary>A container that inserts elements and yields first the element <c>TOrder</c> ranks highest.</summary>
/// <typeparam name="Element">The element type the queue holds.</typeparam>
/// <typeparam name="TOrder">The priority rule that ranks the elements, part of the queue's identity.</typeparam>
public interface IPriorityQueue<Element, TOrder>
    where TOrder : struct, IHeapOrder<Element>
{
    /// <summary>The number of elements in the queue.</summary>
    int Count { get; }

    /// <summary>Adds an element, ranking it by <c>TOrder</c>.</summary>
    /// <param name="item">The element to add.</param>
    void Push(Element item);

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when the queue holds an element; false when it is empty.</returns>
    bool TryPeek(out Element item);

    /// <summary>Removes the highest-priority element and hands it back.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when an element was removed; false when the queue is empty.</returns>
    bool TryPop(out Element item);
}
