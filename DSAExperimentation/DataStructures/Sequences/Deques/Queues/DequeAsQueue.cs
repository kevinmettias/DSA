namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// Any deque restricted to a queue (program S; the general arm of IQueue): enqueue is a push at the back, and peek
// and dequeue read the front, so the deque's other two operations are simply never reached. It adds nothing - a
// configuration that removes capability - and keeps the representation open: over the circular Deque it is
// Queue's own buffer behind one more call, over LinkedDeque a linked queue. Against Queue and LinkedQueue, which
// implement the queue directly, the cost compared is that call and the capability the deque carries unused.
/// <summary>A deque used only at its back for insertion and its front for removal.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TDeque">The deque.</typeparam>
/// <param name="deque">The deque, which this queue owns.</param>
public sealed class DequeAsQueue<Element, TDeque>(TDeque deque) : IQueue<Element>
    where TDeque : class, IDeque<Element>
{
    /// <inheritdoc/>
    public int Count => deque.Count;

    /// <inheritdoc/>
    public void Enqueue(Element item) => deque.PushBack(item);

    /// <inheritdoc/>
    public bool TryPeek(out Element item) => deque.TryPeekFront(out item);

    /// <inheritdoc/>
    public bool TryDequeue(out Element item) => deque.TryPopFront(out item);
}
