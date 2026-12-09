using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Mechanisms.Allocation;

// The consumer contiguous allocation is measured under (program S), kept beside the mechanisms because the Algorithms
// tier may not read Mechanisms: a memory allocator (LC 2502's shape) replaying requests stamped with an owner and frees
// of every run an owner holds - written once against IContiguousAllocator and run unchanged over the run list, the
// scanned cells and the size-indexed sets. The answers are each request's start, or -1 when it is refused, and each
// free's units.
/// <summary>Readings of a memory script that rely on the contiguous allocator contract alone.</summary>
public static class ContiguousReadings
{
    private const int Refused = -1;

    /// <summary>Each step's answer, the script replayed in order.</summary>
    /// <typeparam name="TAllocator">The allocator, with every identity free, which the script runs against.</typeparam>
    /// <param name="allocator">The allocator.</param>
    /// <param name="script">Each step: a request of a size for an owner, or no size to free every run the owner holds.</param>
    /// <returns>A request's start, or -1 when no free run is long enough; a free's count of units released.</returns>
    public static int[] AnswersOf<TAllocator>(TAllocator allocator, IReadOnlyList<(int? Size, int Owner)> script)
        where TAllocator : IContiguousAllocator
    {
        ArgumentNullException.ThrowIfNull(script);
        var runsByOwner = new HashMap<int, List<(int Start, int Length)>>();
        var answers = new int[script.Count];

        for (var step = 0; step < script.Count; step++)
        {
            var (size, owner) = script[step];

            if (size is not { } length)
            {
                answers[step] = Free(allocator, runsByOwner, owner);
                continue;
            }

            answers[step] = Allocate(allocator, runsByOwner, length, owner);
        }

        return answers;
    }

    private static int Free<TAllocator>(TAllocator allocator, HashMap<int, List<(int Start, int Length)>> runsByOwner, int owner)
        where TAllocator : IContiguousAllocator
    {
        if (!runsByOwner.TryGetValue(owner, out var runs))
        {
            return 0;
        }

        var freed = 0;

        foreach (var (start, length) in runs)
        {
            allocator.TryRelease(start, length);
            freed += length;
        }

        runsByOwner.TryRemove(owner);
        return freed;
    }

    private static int Allocate<TAllocator>(TAllocator allocator, HashMap<int, List<(int Start, int Length)>> runsByOwner, int size, int owner)
        where TAllocator : IContiguousAllocator
    {
        if (!allocator.TryAllocate(size, out var start))
        {
            return Refused;
        }

        if (!runsByOwner.TryGetValue(owner, out var runs))
        {
            runs = [];
            runsByOwner.Set(owner, runs);
        }

        runs.Add((start, size));
        return start;
    }
}
