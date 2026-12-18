using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.OrderedSets;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The ordered sets' configurations, each running its contract's suite: the search trees, the AVL tree under both its
// run-time and static order, the skip list, the sorted array, the red-black tree and the order-statistic treap. They
// are generated from OrderedSetConfigurations (phase 5), one per configuration declared Verified; this class keeps
// the seed the randomized configurations draw from.
[LawConfigurations(typeof(OrderedSetConfigurations))]
public static partial class OrderedSetContracts
{
    private const int TreeSeed = 2026;
}
