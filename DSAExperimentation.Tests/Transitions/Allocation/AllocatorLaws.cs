using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The allocators IAllocator's laws run over (the review of 2026-12-09): the free list, a bounded pool small enough to
// refuse, the dedicated smallest-free allocator, its general arm over the int heap, and the scanned flags.
// Its configurations are generated from AllocatorConfigurations (phase 5, P5.2), one per configuration declared
// Verified; this class keeps only what the suite's Create does not supply: the bounded pool's capacity and the first
// number the smallest-free allocators hand out.
[LawConfigurations(typeof(AllocatorConfigurations))]
public static partial class AllocatorLaws
{
    private const int BoundedCapacity = 16;

    private static int Capacity() => BoundedCapacity;

    private static int First() => 0;
}
