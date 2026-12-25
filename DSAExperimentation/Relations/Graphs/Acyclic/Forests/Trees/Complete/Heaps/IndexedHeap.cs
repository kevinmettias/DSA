using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The review's heap family lists indexed heaps among the priority-queue realizations: a binary heap over
// integer keys 0..capacity-1 that knows where each key sits, so a key's priority can be changed in place
// - decrease-key, or any update - in O(log n). Each key is held at most once. That is what Prim's and
// Dijkstra's textbook forms ask of their queue: the frontier holds each vertex once, at its best known
// priority, so it never grows past the vertex count and never carries a stale entry to skip.
//
// It is ComposedIndexedHeap specialized to dense int keys, the binary tree and the swap sift, written by
// hand over three arrays. It is not a witness of IPriorityQueue: that relation releases every element pushed, duplicates
// included, while this one keeps one priority per key and an update replaces it. The order is the static
// TOrder over the priority, as for every heap here.
/// <summary>A binary heap over integer keys, each held once, whose priorities can be updated in place.</summary>
/// <typeparam name="TPriority">The priority each key is ranked by.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class IndexedHeap<TPriority, TOrder> : IIndexedPriorityQueue<int, TPriority, TOrder>
    where TOrder : struct, IHeapOrder<TPriority>
{
    private readonly int[] _keyAt;
    private readonly int[] _positionOf;
    private readonly TPriority[] _priorityOf;

    /// <summary>Creates an empty heap for the keys 0 through <paramref name="capacity"/> - 1.</summary>
    /// <param name="capacity">How many distinct keys the heap can hold, at least 0.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is negative.</exception>
    public IndexedHeap(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _keyAt = new int[capacity];
        _positionOf = new int[capacity];
        _priorityOf = new TPriority[capacity];
        Array.Fill(_positionOf, IndexedQueueConstants.Absent);
    }

    /// <summary>The number of keys in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>How many distinct keys the heap can hold: the keys are 0 through <c>Capacity - 1</c>.</summary>
    public int Capacity => _positionOf.Length;

    /// <summary>Removes every key, in O(n) for the n keys held; the capacity stays.</summary>
    public void Clear()
    {
        for (var position = 0; position < Count; position++)
        {
            _positionOf[_keyAt[position]] = IndexedQueueConstants.Absent;
        }

        Count = 0;
    }

    /// <summary>Decides whether a key is in the heap.</summary>
    /// <param name="key">A key from 0 below the capacity.</param>
    /// <returns>true when the key is held; otherwise false.</returns>
    public bool Contains(int key) => _positionOf[key] != IndexedQueueConstants.Absent;

    /// <summary>Reads the priority a held key carries.</summary>
    /// <param name="key">A key in the heap.</param>
    /// <returns>Its current priority.</returns>
    /// <exception cref="ArgumentException"><paramref name="key"/> is not in the heap.</exception>
    public TPriority PriorityOf(int key) => Contains(key) ? _priorityOf[key] : throw new ArgumentException(IndexedQueueConstants.KeyAbsentMessage, nameof(key));

    /// <summary>Adds a key with a priority, in O(log n).</summary>
    /// <param name="key">A key from 0 below the capacity, not already in the heap.</param>
    /// <param name="priority">The key's priority.</param>
    /// <exception cref="ArgumentException"><paramref name="key"/> is already in the heap.</exception>
    public void Push(int key, TPriority priority)
    {
        if (Contains(key))
        {
            throw new ArgumentException(IndexedQueueConstants.KeyPresentMessage, nameof(key));
        }

        _priorityOf[key] = priority;
        Place(key, Count);
        Count++;
        SiftUp(Count - 1);
    }

    /// <summary>Replaces a held key's priority, moving it up or down as the new priority requires, in O(log n).</summary>
    /// <param name="key">A key in the heap.</param>
    /// <param name="priority">The key's new priority.</param>
    /// <exception cref="ArgumentException"><paramref name="key"/> is not in the heap.</exception>
    public void Update(int key, TPriority priority)
    {
        if (!Contains(key))
        {
            throw new ArgumentException(IndexedQueueConstants.KeyAbsentMessage, nameof(key));
        }

        _priorityOf[key] = priority;
        SiftUp(_positionOf[key]);
        SiftDown(_positionOf[key]);
    }

    /// <summary>Reads the highest-priority key and its priority without removing it.</summary>
    /// <param name="key">The highest-priority key, or 0 when the heap is empty.</param>
    /// <param name="priority">Its priority, or the default when the heap is empty.</param>
    /// <returns>true when the heap holds a key; false when it is empty.</returns>
    public bool TryPeek(out int key, out TPriority priority)
    {
        if (Count == 0)
        {
            key = 0;
            // presumption: allow -- priority is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            priority = default!;
            return false;
        }

        key = _keyAt[0];
        priority = _priorityOf[key];
        return true;
    }

    /// <summary>Removes the highest-priority key and hands it back with its priority, in O(log n).</summary>
    /// <param name="key">The removed key, or 0 when the heap is empty.</param>
    /// <param name="priority">Its priority, or the default when the heap is empty.</param>
    /// <returns>true when a key was removed; false when the heap is empty.</returns>
    public bool TryPop(out int key, out TPriority priority)
    {
        if (!TryPeek(out key, out priority))
        {
            return false;
        }

        Count--;
        Place(_keyAt[Count], 0);
        _positionOf[key] = IndexedQueueConstants.Absent;

        if (Count > 0)
        {
            SiftDown(0);
        }

        return true;
    }

    private void Place(int key, int position)
    {
        _keyAt[position] = key;
        _positionOf[key] = position;
    }

    private bool Outranks(int position, int other) => TOrder.HasPriority(_priorityOf[_keyAt[position]], _priorityOf[_keyAt[other]]);

    private void Swap(int first, int second)
    {
        var key = _keyAt[first];
        Place(_keyAt[second], first);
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

            if (left < Count && Outranks(left, best))
            {
                best = left;
            }

            if (right < Count && Outranks(right, best))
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
