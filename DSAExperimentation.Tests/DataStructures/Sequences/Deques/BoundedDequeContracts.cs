using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques;

// The bounded-deque configurations, each running BoundedDequeContractTests (program S): the fixed array, and every
// deque with a cap - the circular buffer, the two stacks, the blocks, the linked list and the shifting list. They are
// generated from BoundedDequeConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(BoundedDequeConfigurations))]
public static partial class BoundedDequeContracts;
