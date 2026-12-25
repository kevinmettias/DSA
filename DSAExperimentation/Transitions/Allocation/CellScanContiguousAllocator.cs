namespace DSAExperimentation.Transitions.Allocation;

// First-fit with no runs kept (program S; the problem-minimal arm of contiguous allocation): one held flag per identity
// and one recorded length per start, a request scanning the flags from the front for the first stretch of free cells as
// long as it asks. Inside the earliest free run long enough, the count reaches the request at that run's start, so the
// start handed out is first-fit's own - with no list of free runs, no merging on release and no search beyond the walk:
// O(capacity) a request against the run list's O(runs), and O(length) a release.
/// <summary>Hands out the earliest free run long enough for a request, scanning a flag per identity.</summary>
public sealed class CellScanContiguousAllocator : IFirstFitContiguousAllocator
{
    private const int NoRun = 0;

    private readonly bool[] _isHeld;
    private readonly int[] _lengthByStart;

    /// <summary>The number of identities the universe holds.</summary>
    public int Capacity { get; }

    /// <summary>How many identities are currently free.</summary>
    public int FreeCount { get; private set; }

    /// <summary>Creates the allocator with every identity free.</summary>
    /// <param name="capacity">How many identities the universe holds, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
    public CellScanContiguousAllocator(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        (_isHeld, _lengthByStart, Capacity, FreeCount) = (new bool[capacity], new int[capacity], capacity, capacity);
    }

    /// <summary>Hands out the earliest free run long enough for the request.</summary>
    /// <param name="length">How many consecutive identities the run must hold, at least 1.</param>
    /// <param name="start">The run's first identity when one is free; otherwise 0.</param>
    /// <returns>true when a run was handed out; false when no free run is long enough.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    public bool TryAllocate(int length, out int start)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);
        start = EarliestFreeStart(length);

        if (start < 0)
        {
            start = 0;
            return false;
        }

        Hold(start, length);
        return true;
    }

    // The first identity of the earliest stretch of free cells as long as the request, or -1 when none is.
    private int EarliestFreeStart(int length)
    {
        var free = 0;

        for (var cell = 0; cell < Capacity; cell++)
        {
            free++;

            if (_isHeld[cell])
            {
                free = 0;
            }

            if (free == length)
            {
                return cell - length + 1;
            }
        }

        return -1;
    }

    private void Hold(int start, int length)
    {
        Array.Fill(_isHeld, true, start, length);
        _lengthByStart[start] = length;
        FreeCount -= length;
    }

    /// <summary>Takes back a run this allocator handed out.</summary>
    /// <param name="start">The run's first identity, as the allocation returned it.</param>
    /// <param name="length">The run's length, as it was requested.</param>
    /// <returns>true when the run was held; false when it was never handed out or is free already.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    public bool TryRelease(int start, int length)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(length, 1);

        if (!IsHeldRun(start, length))
        {
            return false;
        }

        Array.Fill(_isHeld, false, start, length);
        _lengthByStart[start] = NoRun;
        FreeCount += length;
        return true;
    }

    // A run this allocator handed out begins at the start with exactly this length.
    private bool IsHeldRun(int start, int length) => (uint)start < (uint)Capacity && _lengthByStart[start] == length;
}
