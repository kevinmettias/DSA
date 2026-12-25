using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;

// The problem-minimal indexed priority queue (program S, rung 7; IIndexedPriorityQueue): the entries an indexed heap keeps in
// heap order, kept in no order at all. A push or an update is O(1) and a peek or a pop scans the held keys - the frontier of
// the textbook O(V^2) Dijkstra, which beats every heap on a dense graph, where decrease-keys outnumber pops by the average
// degree and a heap pays O(log V) for each.
/// <summary>An indexed priority queue that keeps its keys in no order and scans them for the first.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority each key is ranked by.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TStorage">The buffer holding the entries.</typeparam>
/// <typeparam name="TPositions">Where each key is in the buffer.</typeparam>
/// <param name="storage">An empty buffer the queue fills; a fixed one bounds how many keys it holds.</param>
/// <param name="positions">A map holding no position for any key the queue will be given.</param>
/// <exception cref="ArgumentException"><paramref name="storage"/> already holds entries.</exception>
public sealed class ScanIndexedQueue<TKey, TPriority, TOrder, TStorage, TPositions>(TStorage storage, TPositions positions)
    : IIndexedPriorityQueue<TKey, TPriority, TOrder>
    where TKey : notnull
    where TOrder : struct, IHeapOrder<TPriority>
    where TStorage : struct, IIndexedBuffer<(TKey Key, TPriority Priority)>
    where TPositions : struct, IPropertyMap<TKey, int>
{
    private readonly KeyedEntries<TKey, TPriority, TStorage, TPositions> _entries = new(storage, positions);

    /// <inheritdoc/>
    public int Count => _entries.Count;

    /// <inheritdoc/>
    public bool Contains(TKey key) => _entries.Contains(key);

    /// <inheritdoc/>
    public TPriority PriorityOf(TKey key) => _entries.Get(_entries.PositionOf(key)).Priority;

    /// <inheritdoc/>
    public void Push(TKey key, TPriority priority)
    {
        _entries.RequireAbsent(key);
        _entries.Add((key, priority));
    }

    /// <inheritdoc/>
    public void Update(TKey key, TPriority priority) => _entries.Set(_entries.PositionOf(key), (key, priority));

    /// <inheritdoc/>
    public bool TryPeek(out TKey key, out TPriority priority) => TryFindFirst(out _, out key, out priority);

    /// <inheritdoc/>
    public bool TryPop(out TKey key, out TPriority priority)
    {
        if (!TryFindFirst(out var position, out key, out priority))
        {
            return false;
        }

        // The last entry takes the place of the one that leaves.
        _entries.Set(position, _entries.Get(_entries.Count - 1));
        _entries.RemoveLast();
        _entries.Forget(key);
        return true;
    }

    /// <inheritdoc/>
    public void Clear() => _entries.Clear();

    // The first of the held entries of highest priority, by a scan.
    private bool TryFindFirst(out int position, out TKey key, out TPriority priority)
    {
        position = 0;

        if (_entries.Count == 0)
        {
            // presumption: allow -- key and priority are only meaningful when this returns true, the TryGetValue
            // out-parameter contract this mirrors.
            key = default!;
            priority = default!;
            return false;
        }

        var first = _entries.Get(0);

        for (var candidate = 1; candidate < _entries.Count; candidate++)
        {
            var entry = _entries.Get(candidate);

            if (TOrder.HasPriority(entry.Priority, first.Priority))
            {
                (position, first) = (candidate, entry);
            }
        }

        (key, priority) = first;
        return true;
    }
}
