using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The partially specialized heap (program S, S2; rung 5 of ARCHITECTURE 21.10's frontier): the binary
// shape and its sift written by hand - parent (i - 1) / 2, children 2i + 1 and 2i + 2, the two-child test
// unrolled, no shape witness and no maintenance witness - while the storage and the priority order stay
// open. It is the point between a closed ComposedHeap or DaryHeap configured binary (shape and sift bound,
// their abstractions still present) and Heap (storage eliminated too, over its own array), so the
// frontier can say how much of a dedicated heap's cost comes from the shape and sift alone.
//
// Its specialization record: it replaces IPriorityQueue; binds arity to 2 and the maintenance to the swap
// sift, and eliminates both abstractions; keeps storage and order open; removes the shape witness's
// branching-factor loop and the strategy indirection; its proof obligation is that the unrolled test takes
// the same child as the d-ary loop at d = 2 (the first of the higher-priority children), so it leaves
// ComposedHeap's binary swap-sift array, which its tests check. Performance evidence waits for item M.
/// <summary>A binary heap with its shape and sift written by hand, over any storage and order.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOrder">The static priority order.</typeparam>
/// <typeparam name="TStorage">The buffer holding the elements level by level.</typeparam>
public sealed class BinaryHeap<Element, TOrder, TStorage> : ICompleteTreeHeap<Element, TOrder, BinaryHeapIndex>
    where TOrder : struct, IHeapOrder<Element>
    where TStorage : struct, IIndexedBuffer<Element>
{
    private readonly TStorage _store;

    /// <inheritdoc/>
    public int Count => _store.Count;

    /// <summary>Creates an empty heap over a buffer.</summary>
    /// <param name="storage">An empty buffer the heap fills; a fixed one bounds how many elements it holds.</param>
    /// <exception cref="ArgumentException"><paramref name="storage"/> already holds elements.</exception>
    public BinaryHeap(TStorage storage)
    {
        if (storage.Count != 0)
        {
            throw new ArgumentException(QueueWorkspace.BufferNotEmptyMessage, nameof(storage));
        }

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
        var index = _store.Count - 1;

        while (index > 0)
        {
            var parent = (index - 1) >> 1;

            if (!TOrder.HasPriority(_store.Get(index), _store.Get(parent)))
            {
                return;
            }

            Swap(index, parent);
            index = parent;
        }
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
        SiftDown();
        return true;
    }

    private void SiftDown()
    {
        var index = 0;
        var best = HighestOf(index);

        while (best != index)
        {
            Swap(index, best);
            index = best;
            best = HighestOf(index);
        }
    }

    // The highest-priority of a position and its two children, by binary arithmetic: a child replaces the
    // best so far only when it strictly outranks it, so the position itself wins every tie and the left
    // child a tie with the right.
    private int HighestOf(int index)
    {
        var count = _store.Count;
        var left = (index << 1) + 1;
        var right = left + 1;
        var best = index;

        if (left < count && TOrder.HasPriority(_store.Get(left), _store.Get(best)))
        {
            best = left;
        }

        if (right < count && TOrder.HasPriority(_store.Get(right), _store.Get(best)))
        {
            best = right;
        }

        return best;
    }

    private void Swap(int first, int second)
    {
        var held = _store.Get(first);
        _store.Set(first, _store.Get(second));
        _store.Set(second, held);
    }
}
