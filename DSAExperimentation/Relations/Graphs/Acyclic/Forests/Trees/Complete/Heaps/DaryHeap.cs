using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The review's heap family (the architecture review of 2026-12-04, its heap discussion): the same
// priority-queue relation Heap implements, with the complete tree's shape supplied as a witness.
// A binary heap is this type with BinaryHeapIndex; the maintenance walk below is one implementation
// over any arity, and the ordering stays the static TOrder argument Heap already takes, so priority
// direction is stated once for every shape.
//
// Push/Pop are O(log n) with a factor of the branching factor when sifting down: a wider tree has
// fewer levels but more children to compare at each one. The O(1) indexed access claim is the same
// Representation-layer assumption Heap's doc comment states.
//
// The array is the third axis (TStorage, an IIndexedBuffer): GrowableIndexedBuffer grows as the heap
// does, and FixedIndexedBuffer fills an array the caller provides and owns, so a heap can be a reusable
// workspace that allocates nothing - a search frontier drained by one run is empty for the next. Pushing
// past a fixed buffer's capacity throws: the caller stated the bound by sizing the array.
/// <summary>A d-ary heap over a chosen complete-tree shape that yields its highest-priority element first.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TTree">The complete-tree shape: binary, ternary, or any wider arity.</typeparam>
/// <typeparam name="TStorage">The buffer holding the tree's nodes level by level: growable, or fixed and caller-owned.</typeparam>
public sealed class DaryHeap<Element, TOrder, TTree, TStorage> : ICompleteTreeHeap<Element, TOrder, TTree>
    where TOrder : struct, IHeapOrder<Element>
    where TTree : struct, ICompleteTreeIndex
    where TStorage : struct, IIndexedBuffer<Element>
{
    private readonly TTree _tree;

    private readonly TStorage _store;

    /// <summary>Creates an empty heap over a tree shape and a buffer.</summary>
    /// <param name="tree">The shape witness carrying the branching factor, for a wide tree.</param>
    /// <param name="storage">An empty buffer the heap fills; a fixed one bounds how many elements the heap can hold.</param>
    /// <exception cref="ArgumentException"><paramref name="storage"/> already holds elements.</exception>
    public DaryHeap(TTree tree, TStorage storage)
    {
        if (storage.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.BufferNotEmptyMessage, nameof(storage));
        }

        _tree = tree;
        _store = storage;
    }

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _store.Count;

    /// <inheritdoc/>
    public Element ElementAt(int position)
    {
        QueueWorkspace.RequirePosition(position, _store.Count);
        return _store.Get(position);
    }

    // The heap's complete tree and its positions for the general engines (AR2.1), computed from the
    // branching factor and read live: right after a push or a pop, not during one.
    internal DaryHeapSuccessors<Element, TTree, TStorage> Successors => new(_tree, _store);

    internal DaryHeapVertices<Element, TStorage> Vertices => new(_store);

    /// <summary>Adds an element to the heap in O(log n).</summary>
    /// <param name="item">The element to add.</param>
    /// <exception cref="InvalidOperationException">A fixed buffer is already at its capacity.</exception>
    public void Push(Element item)
    {
        _store.Add(item);
        SiftUp(_store.Count - 1);
    }

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item)
    {
        if (Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _store.Get(0);
        return true;
    }

    /// <summary>Removes the highest-priority element in O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        var lastIndex = _store.Count - 1;
        Swap(0, lastIndex);
        _store.RemoveLast();

        if (_store.Count > 0)
        {
            SiftDown(0);
        }

        return true;
    }

    private void SiftUp(int index)
    {
        while (index > 0)
        {
            var parent = _tree.Parent(index);

            if (!TOrder.HasPriority(_store.Get(index), _store.Get(parent)))
            {
                return;
            }

            Swap(index, parent);
            index = parent;
        }
    }

    // Stops when HighestPriorityChild reports index itself: no child outranks the current node, so
    // the heap property already holds below it.
    private void SiftDown(int index)
    {
        while (true)
        {
            var highestPriority = HighestPriorityChild(index);

            if (highestPriority == index)
            {
                return;
            }

            Swap(index, highestPriority);
            index = highestPriority;
        }
    }

    private int HighestPriorityChild(int index)
    {
        var highestPriority = index;
        var first = _tree.FirstChild(index);

        for (var offset = 0; offset < _tree.BranchingFactor; offset++)
        {
            var child = first + offset;

            if (child >= _store.Count)
            {
                return highestPriority;
            }

            if (TOrder.HasPriority(_store.Get(child), _store.Get(highestPriority)))
            {
                highestPriority = child;
            }
        }

        return highestPriority;
    }

    private void Swap(int first, int second)
    {
        var held = _store.Get(first);
        _store.Set(first, _store.Get(second));
        _store.Set(second, held);
    }
}
