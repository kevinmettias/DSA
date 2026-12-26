using DSAExperimentation.Products.Sequences;
using DSAExperimentation.Products.Sequences.Arrays;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Transitions.Allocation;

// The smallest-free rule over any priority queue (program S). The numbers from the next never-issued one upward are all free
// and need no storage, so a counter stands for them; only a number released below the counter needs a place, in an
// injected minimum-first IPriorityQueue. Every released number is below the counter, so the queue's root, when there is
// one, is the smallest free number outright, and the two sources never need comparing. SmallestFreeAllocator is this with
// the library's binary heap; the pairing, skew and binomial heaps are other configurations.
//
// A flag per number, by its offset from the first, marks the released ones, so that a number not held - released already,
// or never handed out - is turned away and no number is ever handed out twice at once. The numbers handed out are dense,
// so the flags are an array, doubled as far as the largest number released: a hash set of the released numbers cost LC
// 1845's seat manager 63-77% of its time and 5-11 times its allocation, and a DynamicArray grown one flag at a time
// 25-39%.
//
// A step costs one push or pop of the injected queue and an array read, so its bound is the queue's: O(log n) for the
// binary, binomial and leftist heaps, amortized O(log n) for the pairing and skew heaps. The queue must start empty - a
// number already in it would be handed out without ever having been issued - which the constructor checks.
//
// The universe runs from the first number through int.MaxValue (the 2026-12-09 review): the counter is a long, so it can
// stand one past the last number, and an allocation with no number released and the counter past the end refuses instead
// of wrapping to int.MinValue. A first number of 0 or more keeps every offset from the first within an int.
/// <summary>Hands out the smallest whole number not held, its released numbers kept in any priority queue.</summary>
/// <typeparam name="TQueue">The minimum-first priority queue holding the released numbers.</typeparam>
public sealed class QueueSmallestFreeAllocator<TQueue> : ISmallestFreeAllocator
    where TQueue : class, IPriorityQueue<int, MinHeapOrder<int>>
{
    private readonly TQueue _released;
    private readonly int _first;
    private bool[] _isReleasedByOffset = [];
    private long _nextFresh;

    /// <summary>Creates the allocator over an empty priority queue, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out, 0 or more.</param>
    /// <param name="released">The priority queue the released numbers are kept in, empty.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="first"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="released"/> is not empty.</exception>
    public QueueSmallestFreeAllocator(int first, TQueue released)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);
        ArgumentNullException.ThrowIfNull(released);

        EmptyStart.Require(released.Count, nameof(released));

        (_first, _nextFresh, _released) = (first, first, released);
    }

    /// <inheritdoc/>
    public bool TryAllocate(out int number)
    {
        if (_released.TryPop(out number))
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

    /// <inheritdoc/>
    public bool TryRelease(int number)
    {
        if (!IsIssued(number) || IsReleased(number))
        {
            return false;
        }

        MarkReleased(number - _first);
        _released.Push(number);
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

    private void MarkReleased(int offset)
    {
        if (offset >= _isReleasedByOffset.Length)
        {
            var grown = Math.Max(_isReleasedByOffset.Length * ArrayGrowth.GrowthFactor, offset + 1);
            Array.Resize(ref _isReleasedByOffset, grown);
        }

        _isReleasedByOffset[offset] = true;
    }
}
