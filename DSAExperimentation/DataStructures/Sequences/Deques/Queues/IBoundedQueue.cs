namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// A bounded queue is a queue whose capacity refuses a further insertion; refusing is the bound's
// whole effect - nothing already held is dropped to make room, which would make the bound a
// mechanism rather than an access constraint (ARCHITECTURE 17.6b). Insertion is therefore a Try, so
// this is its own capability rather than a refinement of IQueue, whose Enqueue always succeeds.
/// <summary>
/// A first-in, first-out access relation that holds at most a fixed number of elements and refuses to enqueue when full.
/// </summary>
public interface IBoundedQueue<Element>
{
    /// <summary>The number of elements in the queue.</summary>
    int Count { get; }

    /// <summary>Whether the queue holds as many elements as its capacity allows, so that enqueueing is refused.</summary>
    bool IsFull { get; }

    /// <summary>Adds an element at the back of the queue, unless it is full.</summary>
    /// <param name="item">The element to add.</param>
    /// <returns>true when the element was added; false, changing nothing, when the queue is full.</returns>
    bool TryEnqueue(Element item);

    /// <summary>Reads the front element, the oldest one still queued, without removing it.</summary>
    /// <param name="item">The front element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when the queue holds an element; false when it is empty.</returns>
    bool TryPeek(out Element item);

    /// <summary>Removes the front element, the oldest one still queued.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when an element was removed; false when the queue is empty.</returns>
    bool TryDequeue(out Element item);
}
