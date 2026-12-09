namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// Any priority queue made meldable (program S; the general arm of IMeldablePriorityQueue): a meld moves the smaller
// queue's elements into the larger, one pop and one push each, and keeps whichever queue ends up holding them. The
// smaller-into-larger rule bounds the moves: an element that moves lands in a queue at least twice the size it left,
// so over any sequence of melds it moves O(log n) times. It needs nothing of the queue's representation - which is
// exactly the knowledge every dedicated meldable heap adds, linking roots or merging spines instead of moving
// elements.
/// <summary>Any priority queue made meldable by moving the smaller queue's elements into the larger.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOrder">The static priority ordering.</typeparam>
/// <typeparam name="TQueue">The priority queue holding the elements.</typeparam>
public sealed class QueueAsMeldable<Element, TOrder, TQueue> : IMeldablePriorityQueue<Element, TOrder, QueueAsMeldable<Element, TOrder, TQueue>>
    where TOrder : struct, IHeapOrder<Element>
    where TQueue : class, IPriorityQueue<Element, TOrder>, new()
{
    private TQueue _queue = new();

    /// <inheritdoc/>
    public int Count => _queue.Count;

    /// <inheritdoc/>
    public void Push(Element item) => _queue.Push(item);

    /// <inheritdoc/>
    public bool TryPeek(out Element item) => _queue.TryPeek(out item);

    /// <inheritdoc/>
    public bool TryPop(out Element item) => _queue.TryPop(out item);

    /// <inheritdoc/>
    public void Meld(QueueAsMeldable<Element, TOrder, TQueue> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, this))
        {
            throw new ArgumentException(QueueWorkspace.SelfMeldMessage, nameof(other));
        }

        if (other._queue.Count > _queue.Count)
        {
            (_queue, other._queue) = (other._queue, _queue);
        }

        while (other._queue.TryPop(out var item))
        {
            _queue.Push(item);
        }
    }
}
