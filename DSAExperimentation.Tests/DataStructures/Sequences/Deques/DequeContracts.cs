using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The deque's configurations, each running DequeContractTests (program S): the circular and the linked deque, the
// two-stack deque, the block deque, the shifting list, and the deque composed over three stacks. They are generated
// from DequeConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(DequeConfigurations))]
public static partial class DequeContracts;
