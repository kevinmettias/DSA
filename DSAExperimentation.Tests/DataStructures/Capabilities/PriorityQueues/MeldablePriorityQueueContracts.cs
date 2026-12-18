using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// Meld's configurations, each running MeldablePriorityQueueContractTests under both orders: the three linked heaps
// it was written for, and since the meld family's arms (program S) the binomial and randomized heaps, the array heap
// made meldable by moving elements, the pairing heap made meldable the same way (the review of 2026-12-09), and the
// scanned list.
// Its configurations are generated from MeldablePriorityQueueConfigurations (phase 5), one per configuration
// declared Verified.
[LawConfigurations(typeof(MeldablePriorityQueueConfigurations))]
public static partial class MeldablePriorityQueueContracts;
