namespace DSAExperimentation.DataStructures.Sequences.Deques;

// Any deque with a capacity (program S; the general arm of IBoundedDeque): the injected IDeque holds the items and the
// cap refuses a push once it holds capacity of them, so the circular buffer, the two stacks, the blocks, the linked list
// and the shifting list become the bounded deque's configurations. BoundedDeque is what knowing the bound adds: one
// array of exactly that size, allocated once, which no deque that grows can be.
/// <summary>Any deque refusing a push once it holds a fixed number of items.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TDeque">The deque holding the items.</typeparam>
public sealed class CappedDeque<Element, TDeque> : IBoundedDeque<Element>
    where TDeque : class, IDeque<Element>
{
    private const string NotEmptyMessage = "The deque must start empty.";

    private readonly TDeque _items;
    private readonly int _capacity;

    /// <inheritdoc/>
    public int Count => _items.Count;

    /// <inheritdoc/>
    public bool IsFull => _items.Count == _capacity;

    /// <summary>Creates an empty bounded deque over an empty deque.</summary>
    /// <param name="capacity">The most items the deque may hold, at least 1.</param>
    /// <param name="items">The deque the items are kept in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    /// <exception cref="ArgumentException"><paramref name="items"/> is not empty.</exception>
    public CappedDeque(int capacity, TDeque items)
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
    public bool TryPushFront(Element item)
    {
        if (IsFull)
        {
            return false;
        }

        _items.PushFront(item);
        return true;
    }

    /// <inheritdoc/>
    public bool TryPushBack(Element item)
    {
        if (IsFull)
        {
            return false;
        }

        _items.PushBack(item);
        return true;
    }

    /// <inheritdoc/>
    public bool TryPeekFront(out Element item) => _items.TryPeekFront(out item);

    /// <inheritdoc/>
    public bool TryPeekBack(out Element item) => _items.TryPeekBack(out item);

    /// <inheritdoc/>
    public bool TryPopFront(out Element item) => _items.TryPopFront(out item);

    /// <inheritdoc/>
    public bool TryPopBack(out Element item) => _items.TryPopBack(out item);
}
