using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The smallest-free configurations, each running SmallestFreeAllocatorLawTests (program S): the dedicated allocator over
// the library's binary heap; the general arm over that same heap and five other priority queues; the general arm over
// five ordered sets; and the scanned flags.
// Its configurations are generated from SmallestFreeAllocatorConfigurations (phase 5, P5.2), one per configuration
// declared Verified; this class keeps only what the suite's Create does not supply: the streams the treap's priorities
// and the skip list's towers are drawn from.
[LawConfigurations(typeof(SmallestFreeAllocatorConfigurations))]
public static partial class SmallestFreeAllocatorLaws
{
    private const int TreapSeed = 41;
    private const int SkipListSeed = 43;

    private static Random Priorities() => new(TreapSeed);

    private static Random Towers() => new(SkipListSeed);
}
