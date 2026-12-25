using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Experiments.Families.Allocation;

// The allocators under the plain allocation contract (program S; phase 5, P5.1): any identity free, refusing once every
// one is held. The free list's choice is not the least free identity, so it states this contract alone; the others also
// state the smallest-free refinement and have their own family there. No benchmark class runs this family as such.
/// <summary>The allocator family's configurations.</summary>
[Family(typeof(IAllocator<int>), LawSuite = "AllocatorLawTests")]
public static class AllocatorConfigurations
{
    /// <summary>The free list: the most recently released identity first.</summary>
    /// <returns>An empty allocator.</returns>
    [Configuration("FreeList", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static FreeListAllocator FreeList() => new();

    /// <summary>The bounded allocator.</summary>
    /// <param name="capacity">How many identities it can hold.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("Bounded", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static BoundedAllocator Bounded(int capacity) => new(capacity);

    /// <summary>The dedicated smallest-free allocator.</summary>
    /// <param name="first">The first identity handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("SmallestFree", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified)]
    public static SmallestFreeAllocator SmallestFree(int first) => new(first);

    /// <summary>The general smallest-free allocator over the int-specialized binary heap.</summary>
    /// <param name="first">The first identity handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("QueueInIntHeap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static QueueSmallestFreeAllocator<IntMinBinaryHeap> QueueInIntHeap(int first) => new(first, new());

    /// <summary>The scanned flags.</summary>
    /// <param name="first">The first identity handed out.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("Scan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified)]
    public static ScanSmallestFreeAllocator Scan(int first) => new(first);
}
