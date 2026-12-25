using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The fully composed heap (program S, S2; rung 2 of ARCHITECTURE 21.10's frontier): every dimension the
// array heap has is a type argument - the priority order (IHeapOrder), the complete tree's shape
// (ICompleteTreeIndex: binary, or d-ary by a constructor value), the storage (IIndexedBuffer: fixed,
// growable, segmented), and the maintenance operation (IHeapMaintenance: swap, hole or bottom-up sift).
// Push appends and sifts up; pop moves the last element to the root and sifts down.
//
// ComposedIndexedHeap is this heap over a buffer that records where each key is, and DaryHeap this heap with
// the swap sift. The heaps that eliminate dimensions sit beside it: BinaryHeap writes the binary shape and its sift by hand
// over open storage and order, and Heap writes everything by hand over its own array. All satisfy
// IPriorityQueue, the substitution boundary they are verified and, when measurement reopens, compared
// under, and ICompleteTreeHeap over their shape - configured binary, the narrower binary-heap contract
// they share with the dedicated IntMinBinaryHeap (program S, R4); with the swap sift this heap leaves
// DaryHeap's array after every operation, which its tests check.
/// <summary>An array heap whose order, shape, storage and maintenance are each a type argument.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOrder">The static priority order.</typeparam>
/// <typeparam name="TTree">The complete tree's shape.</typeparam>
/// <typeparam name="TStorage">The buffer holding the elements level by level.</typeparam>
/// <typeparam name="TMaintenance">The sift that restores heap order.</typeparam>
public sealed class ComposedHeap<Element, TOrder, TTree, TStorage, TMaintenance> : ICompleteTreeHeap<Element, TOrder, TTree>
    where TOrder : struct, IHeapOrder<Element>
    where TTree : struct, ICompleteTreeIndex
    where TStorage : struct, IIndexedBuffer<Element>
    where TMaintenance : struct, IHeapMaintenance
{
    private readonly TTree _tree;

    private readonly TStorage _store;

    /// <inheritdoc/>
    public int Count => _store.Count;

    /// <summary>Creates an empty heap over a shape and a buffer.</summary>
    /// <param name="tree">The shape witness, carrying the branching factor for a wide tree.</param>
    /// <param name="storage">An empty buffer the heap fills; a fixed one bounds how many elements it holds.</param>
    /// <exception cref="ArgumentException"><paramref name="storage"/> already holds elements.</exception>
    public ComposedHeap(TTree tree, TStorage storage)
    {
        if (storage.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.BufferNotEmptyMessage, nameof(storage));
        }

        _tree = tree;
        _store = storage;
    }

    /// <inheritdoc/>
    public Element ElementAt(int position)
    {
        QueueWorkspace.RequirePosition(position, _store.Count);
        return _store.Get(position);
    }

    /// <inheritdoc/>
    public void Push(Element item)
    {
        _store.Add(item);
        TMaintenance.SiftUp<Element, TOrder, TTree, TStorage>(_tree, _store, _store.Count - 1);
    }

    /// <summary>Puts another element at a position and moves it to where it belongs, in O(log n).</summary>
    /// <param name="position">A level-order position, from 0 to <c>Count - 1</c>.</param>
    /// <param name="item">The element that takes the place of the one there.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="position"/> is negative or not below <c>Count</c>.</exception>
    public void Replace(int position, Element item)
    {
        QueueWorkspace.RequirePosition(position, _store.Count);
        _store.Set(position, item);

        // Only one of the two moves anything: an element that rose left one of its ancestors in its place.
        TMaintenance.SiftUp<Element, TOrder, TTree, TStorage>(_tree, _store, position);
        TMaintenance.SiftDown<Element, TOrder, TTree, TStorage>(_tree, _store, position);
    }

    /// <inheritdoc/>
    public bool TryPeek(out Element item)
    {
        if (_store.Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true, the TryGet contract.
            item = default!;
            return false;
        }

        item = _store.Get(0);
        return true;
    }

    /// <inheritdoc/>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        var last = _store.Count - 1;
        _store.Set(0, _store.Get(last));
        _store.RemoveLast();

        if (_store.Count > 0)
        {
            TMaintenance.SiftDown<Element, TOrder, TTree, TStorage>(_tree, _store, 0);
        }

        return true;
    }
}
