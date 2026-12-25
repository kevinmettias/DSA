using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;

namespace DSAExperimentation.Tests.Transitions.Scheduling.Deadlines;

// The deadline-schedule configurations, each running DeadlineQueueLawTests (program S), from general to dedicated to
// minimal: the entries in the library's binary heap, a pairing heap, a skew heap and a binomial heap, the binary heap
// fixed (DeadlineQueue), the ring of buckets over the horizon, and the scanned list.
// Its configurations are generated from DeadlineQueueConfigurations (phase 5, P5.2), one per configuration declared
// Verified.
[LawConfigurations(typeof(DeadlineQueueConfigurations))]
public static partial class DeadlineQueueLaws;
