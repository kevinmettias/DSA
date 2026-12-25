namespace DSAExperimentation.Transitions.Allocation;

// The review's allocation family (the architecture review of 2026-12-04, its Mechanisms family) calls
// contiguous allocation a stronger contract than identity allocation: a request names a length as well
// as asking for identities, the identities handed out are consecutive, and a release names the whole
// run back. BoundedAllocator hands out one identity at a time; this is the pooled form an arena or a
// frame allocator needs.
//
// The selection rule is the strategy axis: which free run a request takes changes the start it
// returns, observably, for the same call sequence. Release is exact - the start and length must name a
// run this allocator handed out - so a caller cannot free space it never took or free a run at the
// wrong length.
/// <summary>Hands out contiguous runs of identities from a fixed universe, and takes whole runs back.</summary>
public interface IContiguousAllocator
{
    /// <summary>The number of identities the universe holds.</summary>
    int Capacity { get; }

    /// <summary>How many identities are currently free, allocated to no run.</summary>
    int FreeCount { get; }

    /// <summary>Hands out the first or best free run long enough for a request, by the strategy's rule.</summary>
    /// <param name="length">How many consecutive identities the run must hold, at least 1.</param>
    /// <param name="start">The run's first identity when one is free; otherwise 0.</param>
    /// <returns>true when a run was handed out; false when no free run is long enough.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    bool TryAllocate(int length, out int start);

    /// <summary>Takes back a run this allocator handed out, merging it with any free neighbours.</summary>
    /// <param name="start">The run's first identity, as <see cref="TryAllocate"/> returned it.</param>
    /// <param name="length">The run's length, as it was requested.</param>
    /// <returns>true when the run was held; false when it was never handed out or is free already.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is below 1.</exception>
    bool TryRelease(int start, int length);
}
