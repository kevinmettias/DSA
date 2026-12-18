using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.OrderedSets;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.OrderedSets;

// The order-statistic set's configurations, each running OrderStatisticSetContractTests (program S): the size-augmented
// treap, the sorted array, the Fenwick counts and the two composed trees.
// Its configurations are generated from OrderStatisticSetConfigurations (phase 5), one per configuration declared
// Verified; this class keeps only the seed the treap's priorities are drawn from and the universe the suite uses.
[LawConfigurations(typeof(OrderStatisticSetConfigurations))]
public static partial class OrderStatisticSetContracts
{
    private const int Seed = 2026;
    private const int Universe = 48;
}
