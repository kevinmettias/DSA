using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Windows;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Windows;

// The sliding windows' configurations under maximum, each running WindowAggregateContractTests (program S): the
// monotonic deque, two stacks under the maximum monoid, the heap with lazy deletion, the scan, and the monotonic
// deque's compare-and-evict over bounded storage.
// Its configurations are generated from WindowAggregateConfigurations (phase 5), one per configuration declared
// Verified; this class and its bounded part keep only what the suite's Create does not supply.
[LawConfigurations(typeof(WindowAggregateConfigurations))]
public static partial class WindowAggregateContracts;
