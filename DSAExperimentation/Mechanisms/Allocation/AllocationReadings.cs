namespace DSAExperimentation.Mechanisms.Allocation;

// The consumer the smallest-free rule is measured under (program S), kept beside the mechanisms because the Algorithms
// tier may not read Mechanisms: a seat manager (LC 1845) replaying reservations and releases through any allocator, the
// reserved numbers answered in order - written once against IAllocator and run unchanged over the heaps, the ordered
// sets and the scanned flags.
/// <summary>Readings of a reservation script that rely on the allocator contract alone.</summary>
public static class AllocationReadings
{
    /// <summary>The number each reservation received, the script replayed in order.</summary>
    /// <typeparam name="TAllocator">The allocator, fresh, which the script runs against.</typeparam>
    /// <param name="allocator">The allocator.</param>
    /// <param name="script">Each step: a number to release, or null for a reservation.</param>
    /// <returns>The reserved numbers, one per reservation the allocator granted.</returns>
    public static List<int> ReservationsOf<TAllocator>(TAllocator allocator, IReadOnlyList<int?> script)
        where TAllocator : IAllocator<int>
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
