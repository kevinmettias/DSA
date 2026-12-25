using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

// What turns a queue into one whose priorities can be changed in place: a buffer of (key, priority) entries that records
// where each key is as it is written. An algorithm that moves entries about - any sift, over any tree - moves them through
// Set and need not know that anyone is keeping track, so an indexed heap is a heap over this buffer and not a second heap.
//
// A property map has no removal, so a key that leaves keeps a mark in the position map that says it is absent. The one who
// takes a key out says so with Forget: RemoveLast cannot, because the entry it drops has usually just been copied into the
// place of the one that leaves.
/// <summary>A buffer of keys with their priorities that knows the position of each key.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority type.</typeparam>
/// <typeparam name="TStorage">The buffer holding the entries.</typeparam>
/// <typeparam name="TPositions">Where each key is.</typeparam>
public readonly struct KeyedEntries<TKey, TPriority, TStorage, TPositions> : IIndexedBuffer<(TKey Key, TPriority Priority)>
    where TKey : notnull
    where TStorage : struct, IIndexedBuffer<(TKey Key, TPriority Priority)>
    where TPositions : struct, IPropertyMap<TKey, int>
{
    private readonly TStorage _entries;
    private readonly TPositions _positions;

    /// <summary>Creates the buffer over an empty one and a map of positions.</summary>
    /// <param name="entries">An empty buffer; a fixed one bounds how many keys are held.</param>
    /// <param name="positions">A map holding no position for any key that will be given.</param>
    /// <exception cref="ArgumentException"><paramref name="entries"/> already holds some.</exception>
    public KeyedEntries(TStorage entries, TPositions positions)
    {
        if (entries.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.BufferNotEmptyMessage, nameof(entries));
        }

        _entries = entries;
        _positions = positions;
    }

    /// <inheritdoc/>
    public int Count => _entries.Count;

    /// <inheritdoc/>
    public (TKey Key, TPriority Priority) Get(int index) => _entries.Get(index);

    /// <inheritdoc/>
    public void Set(int index, (TKey Key, TPriority Priority) value)
    {
        _entries.Set(index, value);
        _positions.Set(value.Key, index);
    }

    /// <inheritdoc/>
    public void Add((TKey Key, TPriority Priority) value)
    {
        _entries.Add(value);
        _positions.Set(value.Key, _entries.Count - 1);
    }

    /// <inheritdoc/>
    public void RemoveLast() => _entries.RemoveLast();

    /// <summary>Tells whether a key is held.</summary>
    /// <param name="key">The key.</param>
    /// <returns>True when it is.</returns>
    public bool Contains(TKey key) => _positions.TryGetValue(key, out var position) && position != IndexedQueueConstants.Absent;

    /// <summary>Finds a held key's position.</summary>
    /// <param name="key">A held key.</param>
    /// <returns>The index of its entry.</returns>
    /// <exception cref="ArgumentException">The key is not held.</exception>
    public int PositionOf(TKey key) =>
        _positions.TryGetValue(key, out var position) && position != IndexedQueueConstants.Absent
            ? position
            : throw new ArgumentException(IndexedQueueConstants.KeyAbsentMessage, nameof(key));

    /// <summary>Refuses a key that is already held.</summary>
    /// <param name="key">The key about to be added.</param>
    /// <exception cref="ArgumentException">The key is held.</exception>
    public void RequireAbsent(TKey key)
    {
        if (Contains(key))
        {
            throw new ArgumentException(IndexedQueueConstants.KeyPresentMessage, nameof(key));
        }
    }

    /// <summary>Marks a key whose entry was taken out as no longer held.</summary>
    /// <param name="key">The key.</param>
    public void Forget(TKey key) => _positions.Set(key, IndexedQueueConstants.Absent);

    /// <summary>Stops holding every key, in time proportional to how many there are.</summary>
    public void Clear()
    {
        while (_entries.Count > 0)
        {
            Forget(_entries.Get(_entries.Count - 1).Key);
            _entries.RemoveLast();
        }
    }
}
