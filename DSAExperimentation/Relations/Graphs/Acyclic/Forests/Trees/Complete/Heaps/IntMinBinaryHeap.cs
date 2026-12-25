using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The dedicated minimum binary heap (program S, R4; rung 6 of ARCHITECTURE 21.10's frontier, the heap
// family's first): every axis ComposedHeap opens is eliminated. The shape is the binary arithmetic written
// in, the maintenance the swap sift written in, the storage its own int array doubled as it fills, and the
// order the integer comparison itself - no order witness is called. It declares the binary-heap contract,
// ICompleteTreeHeap<int, MinHeapOrder<int>, BinaryHeapIndex>, naming the order it realizes without using
// it: a smaller int outranks a larger one, which is exactly MinHeapOrder<int>'s CompareTo test.
//
// Its specialization record, from Heap: it replaces Heap<int, MinHeapOrder<int>> under the binary-heap
// contract; binds the element type to int, which lets it eliminate the order witness and HeapArray's list
// and accessors; keeps nothing open. Its proof obligation is that the comparison agrees with
// MinHeapOrder<int> and that the sift keeps Heap's tie rule - a child replaces its parent only when strictly
// smaller, the left child winning a tie with the right - so it leaves Heap's array after every operation,
// which its tests check. Performance evidence waits for item M.
/// <summary>A binary min-heap of integers, written directly over its own array with no configurable part.</summary>
public sealed class IntMinBinaryHeap : ICompleteTreeHeap<int, MinHeapOrder<int>, BinaryHeapIndex>
{
    private int[] _items = new int[ArrayGrowth.InitialCapacity];

    private int _count;

    /// <inheritdoc/>
    public int Count => _count;

    /// <inheritdoc/>
    public int ElementAt(int position)
    {
        QueueWorkspace.RequirePosition(position, _count);
        return _items[position];
    }

    /// <inheritdoc/>
    public void Push(int item)
    {
        if (_count == _items.Length)
        {
            Array.Resize(ref _items, _items.Length * ArrayGrowth.GrowthFactor);
        }

        var index = _count;
        _items[index] = item;
        _count++;

        while (index > 0)
        {
            var parent = (index - 1) >> 1;

            if (_items[index] >= _items[parent])
            {
                return;
            }

            Swap(index, parent);
            index = parent;
        }
    }

    /// <inheritdoc/>
    public bool TryPeek(out int item)
    {
        if (_count == 0)
        {
            item = default;
            return false;
        }

        item = _items[0];
        return true;
    }

    /// <inheritdoc/>
    public bool TryPop(out int item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        _count--;
        _items[0] = _items[_count];
        SiftDown();
        return true;
    }

    // Moves the root down while a child is strictly smaller.
    private void SiftDown()
    {
        var index = 0;
        var least = LeastOf(index);

        while (least != index)
        {
            Swap(index, least);
            index = least;
            least = LeastOf(index);
        }
    }

    // The least of a position and its two children: a child replaces the least so far only when strictly
    // smaller, so the position itself wins every tie and the left child a tie with the right.
    private int LeastOf(int index)
    {
        var left = (index << 1) + 1;
        var right = left + 1;
        var least = index;

        if (left < _count && _items[left] < _items[least])
        {
            least = left;
        }

        if (right < _count && _items[right] < _items[least])
        {
            least = right;
        }

        return least;
    }

    private void Swap(int first, int second) => (_items[first], _items[second]) = (_items[second], _items[first]);
}
