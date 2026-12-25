using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Experiments.Families.Allocation;

// The contiguous allocators (program S; phase 5, P5.1): first fit by a free list and by a scan of one flag per identity,
// best fit by a free list and with the free runs indexed by size in any order-statistic set. Best fit and first fit hand
// out different starts for one script, so the best-fit configurations' answers are not comparable with the first-fit
// baseline's; the family states why, which the benchmark harness reads (P5.3).
/// <summary>The contiguous allocator family's configurations.</summary>
[Family(
    typeof(IContiguousAllocator),
    LawSuite = "ContiguousAllocatorLawTests",
    Benchmark = "ContiguousAllocatorBenchmarks",
    Incomparable = "First-fit and best-fit are two selection rules that hand out different starts for the same requests; the arms "
        + "of each rule agree, which ContiguousAllocatorBenchmarksTests holds.")]
public static class ContiguousAllocatorConfigurations
{
    /// <summary>First fit over a free list.</summary>
    /// <param name="capacity">How many identities the pool holds.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("FirstFit", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static FirstFitContiguousAllocator FirstFit(int capacity) => new(capacity);

    /// <summary>First fit by a scan of one flag per identity.</summary>
    /// <param name="capacity">How many identities the pool holds.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("CellScan", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static CellScanContiguousAllocator CellScan(int capacity) => new(capacity);

    /// <summary>Best fit over a free list.</summary>
    /// <param name="capacity">How many identities the pool holds.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("BestFit", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Comparable = false)]
    public static BestFitContiguousAllocator BestFit(int capacity) => new(capacity);

    /// <summary>Best fit with the free runs indexed by size in the order-statistic treap.</summary>
    /// <param name="capacity">How many identities the pool holds.</param>
    /// <param name="priorities">The stream the treap draws its priorities from.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("SizeIndexedInTreap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Comparable = false)]
    public static SizeIndexedBestFitAllocator<OrderStatisticTreap<long>> SizeIndexedInTreap(int capacity, Random priorities) =>
        new(capacity, new(priorities));

    /// <summary>Best fit with the free runs indexed by size in the sorted array.</summary>
    /// <param name="capacity">How many identities the pool holds.</param>
    /// <returns>An empty allocator.</returns>
    [Configuration("SizeIndexedInSortedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Comparable = false)]
    public static SizeIndexedBestFitAllocator<SortedArraySet<long>> SizeIndexedInSortedArray(int capacity) => new(capacity, new());
}
