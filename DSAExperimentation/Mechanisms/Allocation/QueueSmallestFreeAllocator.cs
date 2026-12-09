using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Mechanisms.Allocation;

// The smallest-free rule over any priority queue (program S; the general arm of smallest-free allocation): the numbers
// from the next never-issued one up need no storage, a counter standing for them, and only a released number needs a
// place - in an injected minimum-first IPriorityQueue, whose root is then the smallest free number outright, with a flag
// per number turning away a release of one not held. SmallestFreeAllocator is this arm with the library's binary heap
// fixed; the pairing, skew and binomial heaps become configurations.
/// <summary>Hands out the smallest whole number not held, its released numbers kept in any priority queue.</summary>
/// <typeparam name="TQueue">The minimum-first priority queue holding the released numbers.</typeparam>
public sealed class QueueSmallestFreeAllocator<TQueue> : IAllocator<int>
    where TQueue : class, IPriorityQueue<int, MinHeapOrder<int>>
{
    private readonly TQueue _released;
    private readonly int _first;
    private bool[] _isReleasedByOffset = [];
    private int _nextFresh;

    /// <summary>Creates the allocator over an empty priority queue, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out.</param>
    /// <param name="released">The priority queue the released numbers are kept in, empty.</param>
    public QueueSmallestFreeAllocator(int first, TQueue released)
    {
        ArgumentNullException.ThrowIfNull(released);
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

        number = _nextFresh++;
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
