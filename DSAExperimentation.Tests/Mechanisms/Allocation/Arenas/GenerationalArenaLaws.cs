using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Mechanisms.Allocation.Arenas;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// The arena configurations, each running GenerationalArenaLawTests (program S): the arena over three growable slot
// allocators - the smallest-free allocator, its general arm over the int heap, and the scanned flags - the dense arena,
// and the free-list arena with no allocator.
public static partial class GenerationalArenaLaws
{
    /// <summary>The arena over the smallest-free allocator.</summary>
    public sealed class SmallestFreeSlots : GenerationalArenaLawTests<GenerationalArena<int, SmallestFreeAllocator>>
    {
        protected override GenerationalArena<int, SmallestFreeAllocator> Create() => new(new SmallestFreeAllocator(0));
    }

    /// <summary>The arena over the general smallest-free arm in the int heap.</summary>
    public sealed class QueueSlots : GenerationalArenaLawTests<GenerationalArena<int, QueueSmallestFreeAllocator<IntMinBinaryHeap>>>
    {
        protected override GenerationalArena<int, QueueSmallestFreeAllocator<IntMinBinaryHeap>> Create() => new(new(0, new()));
    }

    /// <summary>The arena over the scanned flags.</summary>
    public sealed class ScannedSlots : GenerationalArenaLawTests<GenerationalArena<int, ScanSmallestFreeAllocator>>
    {
        protected override GenerationalArena<int, ScanSmallestFreeAllocator> Create() => new(new ScanSmallestFreeAllocator(0));
    }

    /// <summary>The dense arena over the smallest-free allocator.</summary>
    public sealed class Dense : GenerationalArenaLawTests<DenseGenerationalArena<int, SmallestFreeAllocator>>
    {
        protected override DenseGenerationalArena<int, SmallestFreeAllocator> Create() => new(new SmallestFreeAllocator(0));
    }

    /// <summary>The free-list arena.</summary>
    public sealed class FreeList : GenerationalArenaLawTests<FreeListArena<int>>
    {
        protected override FreeListArena<int> Create() => new();
    }
}
