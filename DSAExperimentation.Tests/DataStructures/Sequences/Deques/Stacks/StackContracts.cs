using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Stacks;

// The stack's configurations, each running StackContractTests (program S): a deque restricted to a stack over the
// circular and linked deques, the array, linked and bounded stacks, and the deque over three linked stacks restricted
// to a stack. They are generated from StackConfigurations (phase 5), one per configuration declared Verified; this
// class keeps the room the bounded stack's fixed buffer is given.
[LawConfigurations(typeof(StackConfigurations))]
public static partial class StackContracts
{
    private const int RoomForAScript = 256;
}
