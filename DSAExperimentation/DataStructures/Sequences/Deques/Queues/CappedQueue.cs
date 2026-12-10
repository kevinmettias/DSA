namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// Any queue with a capacity (program S; the general arm of IBoundedQueue): the injected IQueue holds the items and the
// cap refuses an enqueue once it holds capacity of them, so the circular and linked queues and any deque restricted to
// a queue become the bounded queue's configurations. BoundedQueue is what knowing the bound adds: one array of exactly
// that size, allocated once.
/// <summary>Any queue refusing an enqueue once it holds a fixed number of items.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TQueue">The queue holding the items.</typeparam>
public sealed class CappedQueue<Element, TQueue> : IBoundedQueue<Element>
    where TQueue : class, IQueue<Element>
{
    private const string NotEmptyMessage = "The queue must start empty.";

    private readonly TQueue _items;
    private readonly int _capacity;

    /// <inheritdoc/>
    public int Count => _items.Count;

    /// <inheritdoc/>
    public bool IsFull => _items.Count == _capacity;

    /// <summary>Creates an empty bounded queue over an empty queue.</summary>
    /// <param name="capacity">The most items the queue may hold, at least 1.</param>
    /// <param name="items">The queue the items are kept in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    /// <exception cref="ArgumentException"><paramref name="items"/> is not empty.</exception>
    public CappedQueue(int capacity, TQueue items)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        ArgumentNullException.ThrowIfNull(items);

        if (items.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(items));
        }

        (_capacity, _items) = (capacity, items);
    }

    /// <inheritdoc/>
    public bool TryEnqueue(Element item)
    {
        if (IsFull)
        {
            return false;
        }

        _items.Enqueue(item);
        return true;
    }

    /// <inheritdoc/>
    public bool TryPeek(out Element item) => _items.TryPeek(out item);

    /// <inheritdoc/>
    public bool TryDequeue(out Element item) => _items.TryDequeue(out item);
}
