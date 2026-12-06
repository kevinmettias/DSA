namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// The architecture review's endpoint capabilities (2026-12-04; its sequences discussion): a queue is a sequence
// with insertion at one end and removal at the other, so the relation is stated apart from
// CircularBuffer, the representation the concrete Queue facade composes. The TryPeek/TryDequeue
// forms are the contract's absence form, never a throwing Peek/Dequeue, for the same reason the
// stack's are: emptiness is state a caller cannot always know in advance.
/// <summary>A first-in, first-out access relation: insert at one endpoint, read and remove at the other.</summary>
public interface IQueue<Element>
{
    /// <summary>The number of elements in the queue.</summary>
    int Count { get; }

    /// <summary>Adds an element at the back of the queue.</summary>
    /// <param name="item">The element to add.</param>
    void Enqueue(Element item);

    /// <summary>Reads the front element, the oldest one still queued, without removing it.</summary>
    /// <param name="item">The front element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when the queue holds an element; false when it is empty.</returns>
    bool TryPeek(out Element item);

    /// <summary>Removes the front element, the oldest one still queued.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when an element was removed; false when the queue is empty.</returns>
    bool TryDequeue(out Element item);
}
