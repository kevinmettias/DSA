using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Allocation;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The allocators IAllocator's laws run over (the review of 2026-12-09): the free list, a bounded pool small enough to
// refuse, the dedicated smallest-free allocator, its general arm over the int heap, and the scanned flags.
public static partial class AllocatorLaws
{
    private const int BoundedCapacity = 16;

    /// <summary>The free list, most recently released first.</summary>
    public sealed class FreeList : AllocatorLawTests<FreeListAllocator>
    {
        protected override FreeListAllocator Create() => new();
    }

    /// <summary>A bounded pool that fills and refuses.</summary>
    public sealed class Bounded : AllocatorLawTests<BoundedAllocator>
    {
        protected override BoundedAllocator Create() => new(BoundedCapacity);
    }

    /// <summary>The dedicated smallest-free allocator.</summary>
    public sealed class SmallestFree : AllocatorLawTests<SmallestFreeAllocator>
    {
        protected override SmallestFreeAllocator Create() => new(0);
    }

    /// <summary>The general smallest-free arm over the int heap.</summary>
    public sealed class QueueInIntHeap : AllocatorLawTests<QueueSmallestFreeAllocator<IntMinBinaryHeap>>
    {
        protected override QueueSmallestFreeAllocator<IntMinBinaryHeap> Create() => new(0, new());
    }

    /// <summary>The scanned flags.</summary>
    public sealed class Scan : AllocatorLawTests<ScanSmallestFreeAllocator>
    {
        protected override ScanSmallestFreeAllocator Create() => new(0);
    }
}
