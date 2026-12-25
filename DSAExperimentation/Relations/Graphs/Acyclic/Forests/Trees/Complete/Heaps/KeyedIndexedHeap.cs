using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// IndexedHeap with its per-key state in general property storage (program B, B4): a binary heap of keys,
// each held at most once, whose priority can be updated in place in O(log n) - decrease-key, or any
// update - where each key's heap position and priority live in caller-chosen property maps rather than
// arrays indexed by a dense int. So a key may be any type: hashed maps serve a vertex type with no dense
// numbering, dense maps a universe, stamped maps a heap reused across runs with an O(1) reset of each.
// The heap order itself, the keys by position, is a buffer (IIndexedBuffer): fixed for a bounded heap,
// growable or segmented otherwise.
//
// It holds IndexedHeap's law, which its tests hold it to by a model run against IndexedHeap: each key
// once, Push refusing a key present and Update one absent, and pops in priority order. IndexedHeap stays
// for dense int keys, its three users unchanged. The property contracts have no removal, so a key that
// leaves the heap keeps an entry in the position map marking it absent (Absent), and its old priority
// stays in the priority map unread; Clear marks every held key absent and leaves both maps' other
// entries to the caller, who may clear them too.
/// <summary>A binary heap over keys of any type, each held once, its per-key position and priority in caller-chosen property maps.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority each key is ranked by.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TKeys">The buffer holding the keys in heap order.</typeparam>
/// <typeparam name="TPositions">Each key's position in the heap.</typeparam>
/// <typeparam name="TPriorities">Each key's priority.</typeparam>
public sealed class KeyedIndexedHeap<TKey, TPriority, TOrder, TKeys, TPositions, TPriorities> : IIndexedPriorityQueue<TKey, TPriority, TOrder>
    where TKey : notnull
    where TOrder : struct, IHeapOrder<TPriority>
    where TKeys : struct, IIndexedBuffer<TKey>
    where TPositions : struct, IPropertyMap<TKey, int>
    where TPriorities : struct, IPropertyMap<TKey, TPriority>
{
    private const int Absent = -1;
    private const string PresentMessage = "The key is already in the heap.";
    private const string AbsentMessage = "The key is not in the heap.";
    private const string NotEmptyMessage = "The heap's key buffer must start empty.";

    private readonly TKeys _keys;
    private readonly TPositions _positions;
    private readonly TPriorities _priorities;

    /// <summary>Creates an empty heap over a key buffer and two property maps.</summary>
    /// <param name="keys">An empty buffer the heap orders its keys in; a fixed one bounds how many it holds.</param>
    /// <param name="positions">A map holding no position for any key it will be given.</param>
    /// <param name="priorities">A map the heap writes each key's priority to.</param>
    /// <exception cref="ArgumentException">The key buffer already holds elements.</exception>
    public KeyedIndexedHeap(TKeys keys, TPositions positions, TPriorities priorities)
    {
        if (keys.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(keys));
        }

        _keys = keys;
        _positions = positions;
        _priorities = priorities;
    }

    /// <summary>Gets the number of keys in the heap.</summary>
    public int Count => _keys.Count;

    /// <summary>Empties the heap, marking every key it held absent.</summary>
    public void Clear()
    {
        while (_keys.Count > 0)
        {
            _positions.Set(_keys.Get(_keys.Count - 1), Absent);
            _keys.RemoveLast();
        }
    }

    /// <summary>Tells whether a key is in the heap.</summary>
    /// <param name="key">The key.</param>
    /// <returns>True when the heap holds it.</returns>
    public bool Contains(TKey key) => _positions.TryGetValue(key, out var position) && position != Absent;

    /// <summary>Reads a held key's priority.</summary>
    /// <param name="key">A key in the heap.</param>
    /// <returns>Its priority.</returns>
    /// <exception cref="ArgumentException">The key is not in the heap.</exception>
    public TPriority PriorityOf(TKey key) => Contains(key) ? Priority(key) : throw new ArgumentException(AbsentMessage, nameof(key));

    /// <summary>Adds a key with a priority.</summary>
    /// <param name="key">A key not in the heap.</param>
    /// <param name="priority">Its priority.</param>
    /// <exception cref="ArgumentException">The key is already in the heap.</exception>
    public void Push(TKey key, TPriority priority)
    {
        if (Contains(key))
        {
            throw new ArgumentException(PresentMessage, nameof(key));
        }

        _priorities.Set(key, priority);
        _keys.Add(key);
        _positions.Set(key, _keys.Count - 1);
        SiftUp(_keys.Count - 1);
    }

    /// <summary>Changes a held key's priority, moving it to its place.</summary>
    /// <param name="key">A key in the heap.</param>
    /// <param name="priority">Its new priority.</param>
    /// <exception cref="ArgumentException">The key is not in the heap.</exception>
    public void Update(TKey key, TPriority priority)
    {
        if (!Contains(key))
        {
            throw new ArgumentException(AbsentMessage, nameof(key));
        }

        _priorities.Set(key, priority);
        SiftUp(Position(key));
        SiftDown(Position(key));
    }

    /// <summary>Reads the key of highest priority without removing it.</summary>
    /// <param name="key">The key, or the default when the heap is empty.</param>
    /// <param name="priority">Its priority, or the default when the heap is empty.</param>
    /// <returns>True when the heap holds a key.</returns>
    public bool TryPeek(out TKey key, out TPriority priority)
    {
        if (_keys.Count == 0)
        {
            // presumption: allow -- key and priority are only meaningful when this returns true, the
            // TryGetValue out-parameter contract this mirrors.
            key = default!;
            priority = default!;
            return false;
        }

        key = _keys.Get(0);
        priority = Priority(key);
        return true;
    }

    /// <summary>Removes and returns the key of highest priority.</summary>
    /// <param name="key">The key, or the default when the heap is empty.</param>
    /// <param name="priority">Its priority, or the default when the heap is empty.</param>
    /// <returns>True when a key was removed.</returns>
    public bool TryPop(out TKey key, out TPriority priority)
    {
        if (!TryPeek(out key, out priority))
        {
            return false;
        }

        var last = _keys.Get(_keys.Count - 1);
        _keys.RemoveLast();
        _positions.Set(key, Absent);

        if (_keys.Count > 0)
        {
            Place(last, 0);
            SiftDown(0);
        }

        return true;
    }

    private int Position(TKey key)
    {
        _ = _positions.TryGetValue(key, out var position);
        return position;
    }

    private TPriority Priority(TKey key)
    {
        _ = _priorities.TryGetValue(key, out var priority);

        // presumption: allow -- every held key's priority was set when it was pushed or updated.
        return priority!;
    }

    private void Place(TKey key, int position)
    {
        _keys.Set(position, key);
        _positions.Set(key, position);
    }

    private bool Outranks(int position, int other) =>
        TOrder.HasPriority(Priority(_keys.Get(position)), Priority(_keys.Get(other)));

    private void Swap(int first, int second)
    {
        var key = _keys.Get(first);
        Place(_keys.Get(second), first);
        Place(key, second);
    }

    private void SiftUp(int position)
    {
        while (position > 0)
        {
            var parent = (position - 1) / 2;

            if (!Outranks(position, parent))
            {
                return;
            }

            Swap(position, parent);
            position = parent;
        }
    }

    private void SiftDown(int position)
    {
        while (true)
        {
            var best = position;
            var left = (2 * position) + 1;
            var right = left + 1;

            if (left < _keys.Count && Outranks(left, best))
            {
                best = left;
            }

            if (right < _keys.Count && Outranks(right, best))
            {
                best = right;
            }

            if (best == position)
            {
                return;
            }

            Swap(position, best);
            position = best;
        }
    }
}
