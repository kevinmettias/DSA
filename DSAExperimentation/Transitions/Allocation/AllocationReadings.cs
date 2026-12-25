namespace DSAExperimentation.Transitions.Allocation;

// The consumer the smallest-free rule is measured under (program S), kept beside the mechanisms because no family reads
// Mechanisms, the one read ARCHITECTURE.md section 17.2 still withholds: a seat manager (LC 1845) replaying reservations and releases through any allocator, the
// reserved numbers answered in order - written once against ISmallestFreeAllocator and run unchanged over the heaps,
// the ordered sets and the scanned flags. It asks for the refinement, not IAllocator, because the seat it reports is
// the lowest free one, and the benchmark's arms agree only because every arm hands out that same seat.
/// <summary>Readings of a reservation script that rely on the smallest-free contract alone.</summary>
public static class AllocationReadings
{
    /// <summary>The number each reservation received, the script replayed in order.</summary>
    /// <typeparam name="TAllocator">The allocator, fresh, which the script runs against.</typeparam>
    /// <param name="allocator">The allocator.</param>
    /// <param name="script">Each step: a number to release, or null for a reservation.</param>
    /// <returns>The reserved numbers, one per reservation the allocator granted.</returns>
    public static List<int> ReservationsOf<TAllocator>(TAllocator allocator, IReadOnlyList<int?> script)
        where TAllocator : ISmallestFreeAllocator
    {
        ArgumentNullException.ThrowIfNull(script);
        var reserved = new List<int>();

        foreach (var step in script)
        {
            if (step is { } number)
            {
                allocator.TryRelease(number);
            }
            else if (allocator.TryAllocate(out var seat))
            {
                reserved.Add(seat);
            }
        }

        return reserved;
    }
}
