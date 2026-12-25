using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Mechanisms.Allocation;

// Hands out whole numbers from a first one upward, always the smallest not currently held, and takes
// back the numbers it handed out. A mechanism under ARCHITECTURE.md §17.6b: Allocate returns a number
// the caller never stored. The numbers from the next never-issued one upward are all free and need no
// storage, so a counter stands for them; only a number released below the counter needs a place, in
// a min-heap. Every released number is below the counter, so the heap's root, when there is one, is
// the smallest free number outright, and the two sources never need comparing.
//
// A flag per number, by its offset from the first, marks the released ones, so that a number not held
// - released already, or never handed out - is turned away and no number is ever handed out twice at
// once. The numbers handed out are dense, so the flags are an array, doubled as far as the largest
// number released: a hash set of the released numbers cost LC 1845's seat manager 63-77% of its time
// and 5-11 times its allocation, and a DynamicArray grown one flag at a time 25-39%.
//
// The universe runs from the first number through int.MaxValue (the 2026-12-09 review): the counter is
// a long, so it can stand one past the last number, and an allocation with no number released and the
// counter past the end refuses instead of wrapping to int.MinValue. A first number of 0 or more keeps
// every offset from the first within an int.
/// <summary>Hands out the smallest whole number not currently held, from a first number upward.</summary>
public sealed class SmallestFreeAllocator : ISmallestFreeAllocator
{
    private const string ExhaustedMessage = "Every number from the first through int.MaxValue is held.";

    private readonly Heap<int, MinHeapOrder<int>> _releasedInOrder = new();
    private readonly int _first;
    private bool[] _isReleasedByOffset = [];
    private long _nextFresh;

    /// <summary>Creates the allocator with no number held, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out, 0 or more.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="first"/> is negative.</exception>
    public SmallestFreeAllocator(int first)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);
        (_first, _nextFresh) = (first, first);
    }

    /// <summary>Hands out the smallest number not currently held, which is then held.</summary>
    /// <returns>The number handed out.</returns>
    /// <exception cref="InvalidOperationException">Every number from the first through int.MaxValue is held.</exception>
    public int Allocate()
    {
        if (!TryAllocate(out var number))
        {
            throw new InvalidOperationException(ExhaustedMessage);
        }

        return number;
    }

    /// <summary>Hands out the smallest number not currently held, refusing only once every number through int.MaxValue is held.</summary>
    /// <param name="number">The number handed out when one is free; otherwise 0.</param>
    /// <returns>true when a number was handed out; false, changing nothing, when every number of the universe is held.</returns>
    public bool TryAllocate(out int number)
    {
        if (_releasedInOrder.TryPop(out number))
        {
            _isReleasedByOffset[number - _first] = false;
            return true;
        }

        if (_nextFresh > int.MaxValue)
        {
            return false;
        }

        number = (int)_nextFresh++;
        return true;
    }

    /// <summary>Takes back a held number, so that a later <see cref="Allocate"/> can hand it out again.</summary>
    /// <param name="number">The number to take back.</param>
    /// <returns><see langword="true"/> when the number was held; <see langword="false"/> when it was released already or never handed out.</returns>
    public bool TryRelease(int number)
    {
        if (!IsIssued(number) || IsReleased(number))
        {
            return false;
        }

        MarkReleased(number);
        _releasedInOrder.Push(number);
        return true;
    }

    // Handed out at some point: at or above the first number and below the next never-issued one.
    private bool IsIssued(int number) => number >= _first && number < _nextFresh;

    // A number past the flags' end has never been released.
    private bool IsReleased(int number)
    {
        var offset = number - _first;

        return offset < _isReleasedByOffset.Length && _isReleasedByOffset[offset];
    }

    private void MarkReleased(int number)
    {
        var offset = number - _first;

        if (offset >= _isReleasedByOffset.Length)
        {
            var grown = Math.Max(_isReleasedByOffset.Length * ArrayGrowth.GrowthFactor, offset + 1);
            Array.Resize(ref _isReleasedByOffset, grown);
        }

        _isReleasedByOffset[offset] = true;
    }
}
