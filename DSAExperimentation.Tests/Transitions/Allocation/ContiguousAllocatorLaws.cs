using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// The contiguous configurations, each running ContiguousAllocatorLawTests under the rule its type states (program S):
// first-fit over the run list and over the scanned cells, and best-fit over the run list and by size in the
// order-statistic treap and the sorted array.
// Its configurations are generated from ContiguousAllocatorConfigurations (phase 5, P5.2), one per configuration
// declared Verified; this class keeps only what the suite's Create does not supply: the stream the treap's priorities
// are drawn from.
[LawConfigurations(typeof(ContiguousAllocatorConfigurations))]
public static partial class ContiguousAllocatorLaws
{
    private const int TreapSeed = 7;

    private static Random Priorities() => new(TreapSeed);
}
