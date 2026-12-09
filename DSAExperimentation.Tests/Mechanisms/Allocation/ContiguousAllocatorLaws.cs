using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Sequences.Sorted;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The contiguous configurations, each running ContiguousAllocatorLawTests under the rule it states (program S): first-fit
// over the run list and over the scanned cells, and best-fit over the run list and by size in the order-statistic treap
// and the sorted array.
public static partial class ContiguousAllocatorLaws
{
    private const int TreapSeed = 7;

    /// <summary>First-fit over the run list.</summary>
    public sealed class FirstFit : ContiguousAllocatorLawTests<FirstFitContiguousAllocator>
    {
        protected override Fit Rule => Fit.First;

        protected override FirstFitContiguousAllocator Create(int capacity) => new(capacity);
    }

    /// <summary>First-fit over the scanned cells.</summary>
    public sealed class CellScan : ContiguousAllocatorLawTests<CellScanContiguousAllocator>
    {
        protected override Fit Rule => Fit.First;

        protected override CellScanContiguousAllocator Create(int capacity) => new(capacity);
    }

    /// <summary>Best-fit over the run list.</summary>
    public sealed class BestFit : ContiguousAllocatorLawTests<BestFitContiguousAllocator>
    {
        protected override Fit Rule => Fit.Best;

        protected override BestFitContiguousAllocator Create(int capacity) => new(capacity);
    }

    /// <summary>Best-fit by size in the order-statistic treap.</summary>
    public sealed class SizeIndexedInTreap : ContiguousAllocatorLawTests<SizeIndexedBestFitAllocator<OrderStatisticTreap<long>>>
    {
        protected override Fit Rule => Fit.Best;

        protected override SizeIndexedBestFitAllocator<OrderStatisticTreap<long>> Create(int capacity) =>
            new(capacity, new(new Random(TreapSeed)));
    }

    /// <summary>Best-fit by size in the sorted array.</summary>
    public sealed class SizeIndexedInSortedArray : ContiguousAllocatorLawTests<SizeIndexedBestFitAllocator<SortedArraySet<long>>>
    {
        protected override Fit Rule => Fit.Best;

        protected override SizeIndexedBestFitAllocator<SortedArraySet<long>> Create(int capacity) => new(capacity, new());
    }
}
