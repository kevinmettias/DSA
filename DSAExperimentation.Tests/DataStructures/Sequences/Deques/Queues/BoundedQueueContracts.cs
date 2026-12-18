using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Deques.Queues;

// The bounded queue's configurations, each running BoundedQueueContractTests (program S): BoundedQueue written
// directly, the bounded deque restricted to a bounded queue, and queues with a cap - the circular queue, the linked
// queue and the two stacks restricted to a queue. They are generated from BoundedQueueConfigurations (phase 5), one
// per configuration declared Verified.
[LawConfigurations(typeof(BoundedQueueConfigurations))]
public static partial class BoundedQueueContracts;
