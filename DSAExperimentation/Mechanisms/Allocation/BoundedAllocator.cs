using DSAExperimentation.DataStructures;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Mechanisms.Allocation;

// The review's allocation family, the bounded-universe configuration: the identities are 0 through
// capacity - 1, the selection rule is the smallest free identity (the rule SmallestFreeAllocator
// applies to a growable universe), and the availability representation is that allocator's - a
// min-heap of released identities over a flag per identity. The difference is the universe: once
// every identity is held, TryAllocate refuses instead of growing, which is what a fixed pool, an
// arena or a seat map needs.
//
// The flags cover the whole universe, so unlike SmallestFreeAllocator's they never grow; a released
// identity is always below the next never-issued one, so the heap's root, when there is one, is the
// smallest free identity outright. It states ISmallestFreeAllocator over that bounded universe.
/// <summary>Hands out the smallest free identity of a fixed pool, refusing once every identity is held.</summary>
/// <param name="capacity">How many identities the universe holds, at least 1.</param>
public sealed class BoundedAllocator(int capacity) : ISmallestFreeAllocator
{
    private readonly Heap<int, MinHeapOrder<int>> _releasedInOrder = new();
    private readonly bool[] _isReleasedByNumber = capacity >= 1
        ? new bool[capacity]
        : throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "The universe must hold at least one identity.");
    private int _nextFresh;

    /// <summary>Hands out the smallest identity not currently held, which is then held.</summary>
    /// <param name="number">The identity handed out when one is free; otherwise 0.</param>
    /// <returns>true when an identity was handed out; false when every identity is held.</returns>
    public bool TryAllocate(out int number)
    {
        if (_releasedInOrder.TryPop(out number))
        {
            _isReleasedByNumber[number] = false;
            return true;
        }

        if (_nextFresh < capacity)
        {
            number = _nextFresh++;
            return true;
        }

        number = 0;
        return false;
    }

    /// <summary>Takes back a held identity, so a later allocation can hand it out again.</summary>
    /// <param name="number">The identity to take back.</param>
    /// <returns>true when the identity was held; false when it was released already or never handed out.</returns>
    public bool TryRelease(int number)
    {
        if (number < 0 || number >= _nextFresh || _isReleasedByNumber[number])
        {
            return false;
        }

        _isReleasedByNumber[number] = true;
        _releasedInOrder.Push(number);
        return true;
    }
}
