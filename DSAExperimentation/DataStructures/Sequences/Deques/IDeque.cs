namespace DSAExperimentation.DataStructures.Sequences.Deques;

// The architecture review's endpoint capabilities (2026-12-04; its sequences discussion): a deque is a sequence
// with both endpoints usable for insertion, reading and removal, so the relation is stated apart
// from CircularBuffer, the representation the concrete Deque derives from. The facades keep their
// restricted surface - a stack or queue is a facade over a subset of these operations, never a
// deque that also exposes the rest.
/// <summary>An access relation that inserts, reads and removes at either endpoint of a sequence.</summary>
public interface IDeque<Element>
{
    /// <summary>The number of elements in the deque.</summary>
    int Count { get; }

    /// <summary>Adds an element at the front.</summary>
    /// <param name="item">The element to add.</param>
    void PushFront(Element item);

    /// <summary>Adds an element at the back.</summary>
    /// <param name="item">The element to add.</param>
    void PushBack(Element item);

    /// <summary>Reads the front element without removing it.</summary>
    /// <param name="item">The front element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when the deque holds an element; false when it is empty.</returns>
    bool TryPeekFront(out Element item);

    /// <summary>Reads the back element without removing it.</summary>
    /// <param name="item">The back element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when the deque holds an element; false when it is empty.</returns>
    bool TryPeekBack(out Element item);

    /// <summary>Removes the front element.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when an element was removed; false when the deque is empty.</returns>
    bool TryPopFront(out Element item);

    /// <summary>Removes the back element.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the deque is empty.</param>
    /// <returns>true when an element was removed; false when the deque is empty.</returns>
    bool TryPopBack(out Element item);
}
