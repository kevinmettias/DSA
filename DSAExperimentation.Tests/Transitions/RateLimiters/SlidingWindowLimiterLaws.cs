using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The sliding-window configurations, each running SlidingWindowLimiterLawTests (program S): the ring of per-moment slots,
// summed on each call or kept as a running total,
// and the log of admission moments in three bounded queues - the fixed array, the bounded deque restricted to a queue,
// and the linked queue with a cap. They are generated from SlidingWindowLimiterConfigurations (phase 5), one per
// configuration declared Verified.
[LawConfigurations(typeof(SlidingWindowLimiterConfigurations))]
public static partial class SlidingWindowLimiterLaws;
