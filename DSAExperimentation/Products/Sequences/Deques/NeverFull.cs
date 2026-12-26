using DSAExperimentation.Products.Sequences.Circular;

namespace DSAExperimentation.Products.Sequences.Deques;

// The other way round from CappedDeque: that one gives a growable deque a bound, this one lets a computation that asks for a
// bounded deque run over the buffer that grows. It is a struct, so such a computation calls the buffer directly.
/// <summary>An unbounded buffer read as a bounded deque whose bound is never reached.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <param name="buffer">The buffer.</param>
internal readonly struct NeverFull<Element>(CircularBuffer<Element, UnboundedCapacity> buffer) : IBoundedDeque<Element>
{
    /// <inheritdoc/>
    public int Count => buffer.Count;

    /// <inheritdoc/>
    public bool IsFull => false;

    /// <inheritdoc/>
    public bool TryPushFront(Element item) => buffer.TryPushFront(item);

    /// <inheritdoc/>
    public bool TryPushBack(Element item) => buffer.TryPushBack(item);

    /// <inheritdoc/>
    public bool TryPeekFront(out Element item) => buffer.TryPeekFront(out item);

    /// <inheritdoc/>
    public bool TryPeekBack(out Element item) => buffer.TryPeekBack(out item);

    /// <inheritdoc/>
    public bool TryPopFront(out Element item) => buffer.TryPopFront(out item);

    /// <inheritdoc/>
    public bool TryPopBack(out Element item) => buffer.TryPopBack(out item);
}
