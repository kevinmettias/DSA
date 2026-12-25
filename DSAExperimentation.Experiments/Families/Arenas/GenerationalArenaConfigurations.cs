using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Transitions.Allocation;
using DSAExperimentation.Transitions.Allocation.Arenas;

namespace DSAExperimentation.Experiments.Families.Arenas;

// The generational arenas (program S; phase 5, P5.1): the general arena over any slot allocator and generation rule, the
// dense arena of packed positions, the dedicated free-list arena, and the arena with permanent handles (R9), which takes
// its scope from the caller.
/// <summary>The generational arena family's configurations.</summary>
[Family(typeof(IGenerationalArena<int>), LawSuite = "GenerationalArenaLawTests", Benchmark = "GenerationalArenaBenchmarks")]
[UnbuiltConfiguration(
    "WideGenerations",
    Rung.Closed,
    ConfigurationRole.General,
    ConfigurationStatus.Excluded,
    "A 64-bit generation widens every slot and handle by four bytes, and the permanent-handle arena already gives exact permanence without it.")]
public static class GenerationalArenaConfigurations
{
    /// <summary>The general arena over the smallest-free allocator, generations wrapping.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("SmallestFreeSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true, Baseline = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GenerationalArena<int, SmallestFreeAllocator, WrappingGenerations> SmallestFreeSlots() => new(new SmallestFreeAllocator(0));

    /// <summary>The general arena over the smallest-free allocator in the int-specialized heap.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("QueueSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GenerationalArena<int, QueueSmallestFreeAllocator<IntMinBinaryHeap>, WrappingGenerations> QueueSlots() => new(new(0, new()));

    /// <summary>The general arena over the scanned flags.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("ScannedSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GenerationalArena<int, ScanSmallestFreeAllocator, WrappingGenerations> ScannedSlots() => new(new ScanSmallestFreeAllocator(0));

    /// <summary>The general arena over the smallest-free allocator, spent slots retired.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("RetiringSmallestFreeSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GenerationalArena<int, SmallestFreeAllocator, RetiringGenerations> RetiringSmallestFreeSlots() => new(new SmallestFreeAllocator(0));

    /// <summary>The general arena over the free-list allocator: the free-list rule composed.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("FreeListSlots", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static GenerationalArena<int, FreeListAllocator, WrappingGenerations> FreeListSlots() => new(new FreeListAllocator());

    /// <summary>The dense arena of packed positions.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("Dense", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static DenseGenerationalArena<int, SmallestFreeAllocator> Dense() => new(new SmallestFreeAllocator(0));

    /// <summary>The dedicated free-list arena.</summary>
    /// <returns>An empty arena.</returns>
    [Configuration("FreeList", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Measured, Benchmarked = true,
        MeasuredRun = "run 34", MeasuredStanding = MeasurementStanding.Established, MeasuredMetrics = MeasurementMetric.ExecutionTime | MeasurementMetric.AllocatedBytes)]
    public static FreeListArena<int> FreeList() => new();

    /// <summary>The arena with permanent handles, over the smallest-free allocator and the caller's scope.</summary>
    /// <param name="scope">The scope every handle carries, not 0.</param>
    /// <returns>An empty arena.</returns>
    [Configuration("PermanentHandles", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified)]
    public static PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations> PermanentHandles(int scope) =>
        new(new SmallestFreeAllocator(0), scope);
}
