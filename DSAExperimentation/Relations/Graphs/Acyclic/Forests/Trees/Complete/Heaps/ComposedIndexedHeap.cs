using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Maps;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The indexed heap with every dimension open, built from the heap that has them: ComposedHeap over (key, priority) entries
// whose buffer, KeyedEntries, records where each key is. Whatever the heap can be given this one can too - a wider tree,
// where a decrease-key is cheaper and a pop dearer, a fixed or segmented buffer, any of the sifts - and its keys are of any
// type, with their positions in a map the caller chooses: hashed for keys with no dense numbering, an array over a dense
// universe, a stamped one for a heap reused across runs.
//
// IndexedHeap is its specialization to dense int keys, the binary tree and the swap sift, written by hand over three arrays.
// With the same tree and sift the two release equal priorities in the same order, which the tests check.
//
// A key that leaves stays in the position map marked absent, and Clear marks every held key so; the caller may clear the map
// too.
/// <summary>A heap over keys of any type, each held once, whose priorities can be updated in place.</summary>
/// <typeparam name="TKey">The key type.</typeparam>
/// <typeparam name="TPriority">The priority each key is ranked by.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TTree">The complete tree's shape.</typeparam>
/// <typeparam name="TStorage">The buffer holding the entries level by level.</typeparam>
/// <typeparam name="TPositions">Where each key is in the heap.</typeparam>
/// <typeparam name="TMaintenance">The sift that restores heap order.</typeparam>
/// <param name="tree">The shape witness, carrying the branching factor for a wide tree.</param>
/// <param name="storage">An empty buffer the heap fills; a fixed one bounds how many keys it holds.</param>
/// <param name="positions">A map holding no position for any key the heap will be given.</param>
/// <exception cref="ArgumentException"><paramref name="storage"/> already holds entries.</exception>
public sealed class ComposedIndexedHeap<TKey, TPriority, TOrder, TTree, TStorage, TPositions, TMaintenance>(
    TTree tree, TStorage storage, TPositions positions) : IIndexedPriorityQueue<TKey, TPriority, TOrder>
    where TKey : notnull
    where TOrder : struct, IHeapOrder<TPriority>
    where TTree : struct, ICompleteTreeIndex
    where TStorage : struct, IIndexedBuffer<(TKey Key, TPriority Priority)>
    where TPositions : struct, IPropertyMap<TKey, int>
    where TMaintenance : struct, IHeapMaintenance
{
    private readonly KeyedEntries<TKey, TPriority, TStorage, TPositions> _entries = new(storage, positions);

    // The same buffer: a buffer is a handle, and its copies share what it holds.
    private readonly ComposedHeap<(TKey Key, TPriority Priority), EntryOrder<TKey, TPriority, TOrder>, TTree,
        KeyedEntries<TKey, TPriority, TStorage, TPositions>, TMaintenance> _heap = new(tree, new(storage, positions));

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
        _heap.Push((key, priority));
    }

    /// <inheritdoc/>
    public void Update(TKey key, TPriority priority) => _heap.Replace(_entries.PositionOf(key), (key, priority));

    /// <inheritdoc/>
    public bool TryPeek(out TKey key, out TPriority priority)
    {
        var isHeld = _heap.TryPeek(out var top);
        (key, priority) = top;
        return isHeld;
    }

    /// <inheritdoc/>
    public bool TryPop(out TKey key, out TPriority priority)
    {
        var isHeld = _heap.TryPop(out var top);
        (key, priority) = top;

        if (isHeld)
        {
            _entries.Forget(key);
        }

        return isHeld;
    }

    /// <inheritdoc/>
    public void Clear() => _entries.Clear();
}
