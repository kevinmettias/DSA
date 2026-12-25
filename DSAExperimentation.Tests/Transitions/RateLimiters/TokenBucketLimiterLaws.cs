using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Timed;

namespace DSAExperimentation.Tests.Transitions.RateLimiters;

// The token-bucket configurations, each running TokenBucketLimiterLawTests (the review of 2026-12-09): the bucket of
// tokens and GCRA's single theoretical arrival time. They are generated from RateLimitPolicyConfigurations (phase 5),
// one per configuration declared Verified.
[LawConfigurations(typeof(RateLimitPolicyConfigurations))]
public static partial class TokenBucketLimiterLaws;
