namespace DSAExperimentation.Transitions.Allocation;

// Best-fit trades the scan for tighter packing: a request takes the smallest run long enough, which
// should leave the larger runs whole for larger requests. Which rule serves a workload is what the
// pair exists to compare.
/// <summary>Hands out the smallest free run long enough for a request.</summary>
/// <param name="capacity">How many identities the universe holds, at least 1.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is below 1.</exception>
public sealed class BestFitContiguousAllocator(int capacity) : IBestFitContiguousAllocator
{
    private readonly ContiguousFreeRuns _runs = new(capacity);

    /// <summary>The number of identities the universe holds.</summary>
    public int Capacity { get; } = capacity;

    /// <summary>How many identities are currently free.</summary>
    public int FreeCount => _runs.FreeCount;

    /// <summary>Hands out the smallest free run long enough for the request.</summary>
    /// <param name="length">How many consecutive identities the run must hold, at least 1.</param>
    /// <param name="start">The run's first identity when one is free; otherwise 0.</param>
    /// <returns>true when a run was handed out; false when no free run is long enough.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    public bool TryAllocate(int length, out int start) => _runs.TryAllocate(length, AllocationFit.Best, out start);

    /// <summary>Takes back a run this allocator handed out.</summary>
    /// <param name="start">The run's first identity, as the allocation returned it.</param>
    /// <param name="length">The run's length, as it was requested.</param>
    /// <returns>true when the run was held; false when it was never handed out or is free already.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    public bool TryRelease(int start, int length) => _runs.TryRelease(start, length);
}
