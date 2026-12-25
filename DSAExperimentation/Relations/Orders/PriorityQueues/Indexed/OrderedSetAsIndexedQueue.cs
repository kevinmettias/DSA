using DSAExperimentation.Relations.Maps;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

// The textbook alternative to a heap that knows where its keys are: any ordered set that can delete is an indexed priority
// queue. Its least member is the first key, and a key changes its priority by leaving the set and entering again. A heap
// must track where every key moves; an ordered set finds the entry again by comparing it, so all that is kept beside it is
// each key's entry. A search over a graph, a spanning tree or a set of keys that lapse then runs over any balanced tree or
// skip list the library has.
/// <summary>An indexed priority queue whose entries are kept in an ordered set.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority type.</typeparam>
/// <typeparam name="TOrder">Which priority comes first.</typeparam>
/// <typeparam name="TEntries">The ordered set the entries are kept in.</typeparam>
public sealed class OrderedSetAsIndexedQueue<TKey, TPriority, TOrder, TEntries> : IIndexedPriorityQueue<TKey, TPriority, TOrder>
    where TKey : notnull
    where TOrder : struct, IHeapOrder<TPriority>
    where TEntries : class, IRemovableOrderedSet<QueuedEntry<TKey, TPriority, TOrder>>
{
    private const string NotEmptyMessage = "The ordered set must start empty.";

    private readonly TEntries _entries;
    private readonly HashMap<TKey, QueuedEntry<TKey, TPriority, TOrder>> _entryOf = new();
    private long _arrivals;

    /// <summary>Makes a queue of an empty ordered set, which nothing else may then change.</summary>
    /// <param name="entries">The set to keep the entries in.</param>
    /// <exception cref="ArgumentException"><paramref name="entries"/> is not empty.</exception>
    public OrderedSetAsIndexedQueue(TEntries entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        if (entries.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(entries));
        }

        _entries = entries;
    }

    /// <inheritdoc/>
    public int Count => _entries.Count;

    /// <inheritdoc/>
    public bool Contains(TKey key) => _entryOf.HasKey(key);

    /// <inheritdoc/>
    public TPriority PriorityOf(TKey key) => EntryOf(key).Priority;

    /// <inheritdoc/>
    public void Push(TKey key, TPriority priority)
    {
        if (_entryOf.HasKey(key))
        {
            throw new ArgumentException(IndexedQueueConstants.KeyPresentMessage, nameof(key));
        }

        Enter(key, priority);
    }

    /// <inheritdoc/>
    public void Update(TKey key, TPriority priority)
    {
        _entries.TryDelete(EntryOf(key));
        Enter(key, priority);
    }

    /// <inheritdoc/>
    public bool TryPeek(out TKey key, out TPriority priority)
    {
        var found = _entries.TryGetMinimum(out var first);
        (key, priority) = (first.Key, first.Priority);
        return found;
    }

    /// <inheritdoc/>
    public bool TryPop(out TKey key, out TPriority priority)
    {
        if (!TryPeek(out key, out priority))
        {
            return false;
        }

        _entries.TryDelete(EntryOf(key));
        _entryOf.TryRemove(key);
        return true;
    }

    /// <inheritdoc/>
    public void Clear()
    {
        while (TryPop(out _, out _))
        {
        }
    }

    private QueuedEntry<TKey, TPriority, TOrder> EntryOf(TKey key) =>
        _entryOf.TryGetValue(key, out var entry) ? entry : throw new ArgumentException(IndexedQueueConstants.KeyAbsentMessage, nameof(key));

    private void Enter(TKey key, TPriority priority)
    {
        var entry = new QueuedEntry<TKey, TPriority, TOrder>(key, priority, _arrivals++);
        _entries.Insert(entry);
        _entryOf.Set(key, entry);
    }
}
