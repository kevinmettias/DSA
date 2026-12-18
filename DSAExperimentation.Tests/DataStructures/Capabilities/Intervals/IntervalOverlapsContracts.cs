using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Intervals;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Intervals;

// The interval collections' configurations, each running IntervalOverlapsContractTests (program S): the merged sorted
// array, the interval search tree, coverage counts in the range Fenwick tree, the dedicated sum range tree, the lazy
// segment tree, difference trees and the plain array, and the scanned list. They are generated from
// IntervalOverlapConfigurations (phase 5), one per configuration declared Verified; this class keeps the tree's seed.
[LawConfigurations(typeof(IntervalOverlapConfigurations))]
public static partial class IntervalOverlapsContracts
{
    private const int TreeSeed = 12;
}
