using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Mechanisms.Allocation.Arenas;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// The arena configurations, each running GenerationalArenaLawTests (program S): the arena over three growable slot
// allocators - the smallest-free allocator, its general arm over the int heap, and the scanned flags - the first again
// under the retiring generation rule, the arena over the free-list allocator, the dense arena, and the free-list arena
// with no allocator - the same rule fused into its slot array.
public static partial class GenerationalArenaLaws
{
    /// <summary>The arena over the smallest-free allocator.</summary>
    public sealed class SmallestFreeSlots : GenerationalArenaLawTests<GenerationalArena<int, SmallestFreeAllocator, WrappingGenerations>>
    {
        protected override GenerationalArena<int, SmallestFreeAllocator, WrappingGenerations> Create() => new(new SmallestFreeAllocator(0));
    }

    /// <summary>The arena over the general smallest-free arm in the int heap.</summary>
    public sealed class QueueSlots : GenerationalArenaLawTests<GenerationalArena<int, QueueSmallestFreeAllocator<IntMinBinaryHeap>, WrappingGenerations>>
    {
        protected override GenerationalArena<int, QueueSmallestFreeAllocator<IntMinBinaryHeap>, WrappingGenerations> Create() => new(new(0, new()));
    }

    /// <summary>The arena over the scanned flags.</summary>
    public sealed class ScannedSlots : GenerationalArenaLawTests<GenerationalArena<int, ScanSmallestFreeAllocator, WrappingGenerations>>
    {
        protected override GenerationalArena<int, ScanSmallestFreeAllocator, WrappingGenerations> Create() => new(new ScanSmallestFreeAllocator(0));
    }

    /// <summary>The arena over the smallest-free allocator, retiring a slot whose generations are spent.</summary>
    public sealed class RetiringSmallestFreeSlots
        : GenerationalArenaLawTests<GenerationalArena<int, SmallestFreeAllocator, RetiringGenerations>>
    {
        protected override GenerationalArena<int, SmallestFreeAllocator, RetiringGenerations> Create() =>
            new(new SmallestFreeAllocator(0));
    }

    /// <summary>The arena over the free-list allocator: the free-list arena's rule, composed.</summary>
    public sealed class FreeListSlots : GenerationalArenaLawTests<GenerationalArena<int, FreeListAllocator, WrappingGenerations>>
    {
        protected override GenerationalArena<int, FreeListAllocator, WrappingGenerations> Create() => new(new FreeListAllocator());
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
