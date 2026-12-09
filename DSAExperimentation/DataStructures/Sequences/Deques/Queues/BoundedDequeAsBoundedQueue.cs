namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// Any bounded deque restricted to a bounded queue (program S; the general arm of IBoundedQueue): an enqueue is a
// push at the back that the deque may refuse when full, and peek and dequeue read the front. It removes capability
// and adds none, against BoundedQueue, which holds its bounded buffer directly.
/// <summary>A bounded deque used only at its back for insertion and its front for removal.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TDeque">The bounded deque.</typeparam>
/// <param name="deque">The bounded deque, which this queue owns.</param>
public sealed class BoundedDequeAsBoundedQueue<Element, TDeque>(TDeque deque) : IBoundedQueue<Element>
    where TDeque : class, IBoundedDeque<Element>
{
    /// <inheritdoc/>
    public int Count => deque.Count;

    /// <inheritdoc/>
    public bool IsFull => deque.IsFull;

    /// <inheritdoc/>
    public bool TryEnqueue(Element item) => deque.TryPushBack(item);

    /// <inheritdoc/>
    public bool TryPeek(out Element item) => deque.TryPeekFront(out item);

    /// <inheritdoc/>
    public bool TryDequeue(out Element item) => deque.TryPopFront(out item);
}
