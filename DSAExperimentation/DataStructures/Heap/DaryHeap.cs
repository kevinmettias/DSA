namespace DSAExperimentation.DataStructures.Heap;

// The review's heap family (the architecture review of 2026-12-04, its heap discussion): the same
// priority-queue relation Heap implements, with the complete tree's shape supplied as a witness.
// A binary heap is this type with BinaryHeapIndex; the maintenance walk below is one implementation
// over any arity, and the ordering stays the static TOrder argument Heap already takes, so priority
// direction is stated once for every shape.
//
// Push/Pop are O(log n) with a factor of the branching factor when sifting down: a wider tree has
// fewer levels but more children to compare at each one. The O(1) indexed access claim is the same
// Representation-layer assumption Heap's doc comment states.
/// <summary>A d-ary heap over a chosen complete-tree shape that yields its highest-priority element first.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TTree">The complete-tree shape: binary, ternary, or any wider arity.</typeparam>
/// <param name="tree">The shape witness carrying the branching factor, for a wide tree.</param>
public sealed class DaryHeap<Element, TOrder, TTree>(TTree tree) : IPriorityQueue<Element, TOrder>
    where TOrder : struct, IHeapOrder<Element>
    where TTree : struct, ICompleteTreeIndex
{
    private readonly TTree _tree = tree;

    private readonly HeapArray<Element> _store = new();

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _store.Count;

    /// <summary>Adds an element to the heap in O(log n).</summary>
    /// <param name="item">The element to add.</param>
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
        _store.Swap(0, lastIndex);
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

            _store.Swap(index, parent);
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

            _store.Swap(index, highestPriority);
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
}
