namespace DSAExperimentation.DataStructures.Sequences.Deques;

// The review's endpoint capabilities (the architecture review of 2026-12-04, its sequences discussion):
// a bounded deque is the both-ended relation whose capacity refuses the next push. It is its own
// capability for the reason IBoundedQueue is: insertion is a Try, where IDeque's PushFront and PushBack
// always succeed, and refusing is the bound's whole effect - nothing held is dropped to make room.
/// <summary>An access relation that inserts, reads and removes at either end, holding at most a fixed number of elements.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public interface IBoundedDeque<Element>
{
    /// <summary>The number of elements in the deque.</summary>
    int Count { get; }

    /// <summary>Whether the deque holds as many elements as its capacity allows, so that a push is refused.</summary>
    bool IsFull { get; }

    /// <summary>Adds an element at the front, unless the deque is full.</summary>
    /// <param name="item">The element to add.</param>
    /// <returns>true when the element was added; false, changing nothing, when the deque is full.</returns>
    bool TryPushFront(Element item);

    /// <summary>Adds an element at the back, unless the deque is full.</summary>
    /// <param name="item">The element to add.</param>
    /// <returns>true when the element was added; false, changing nothing, when the deque is full.</returns>
    bool TryPushBack(Element item);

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
