using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The queue's configurations, each running QueueContractTests (program S): a deque restricted to a queue over the
// circular and linked deques, queues composed from two stacks or a stack triple, and the circular and linked queues
// written directly. They are generated from QueueConfigurations (phase 5), one per configuration declared Verified.
[LawConfigurations(typeof(QueueConfigurations))]
public static partial class QueueContracts;
