using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Transitions.Allocation;

// The smallest-free rule with the library's binary heap for the released numbers: QueueSmallestFreeAllocator, where the
// work is, with the choice made, and Allocate for a caller to whom running out is an error. A mechanism under
// ARCHITECTURE.md §17.6b: it returns a number the caller never stored.
/// <summary>Hands out the smallest whole number not currently held, from a first number upward.</summary>
public sealed class SmallestFreeAllocator : ISmallestFreeAllocator
{
    private const string ExhaustedMessage = "Every number from the first through int.MaxValue is held.";

    private readonly QueueSmallestFreeAllocator<Heap<int, MinHeapOrder<int>>> _numbers;

    /// <summary>Creates the allocator with no number held, handing out numbers from a first one upward.</summary>
    /// <param name="first">The smallest number it hands out, 0 or more.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="first"/> is negative.</exception>
    public SmallestFreeAllocator(int first) => _numbers = new(first, new());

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
    public bool TryAllocate(out int number) => _numbers.TryAllocate(out number);

    /// <summary>Takes back a held number, so that a later <see cref="Allocate"/> can hand it out again.</summary>
    /// <param name="number">The number to take back.</param>
    /// <returns><see langword="true"/> when the number was held; <see langword="false"/> when it was released already or never handed out.</returns>
    public bool TryRelease(int number) => _numbers.TryRelease(number);
}
