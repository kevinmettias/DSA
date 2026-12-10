using DSAExperimentation.Mechanisms.RateLimiters;

namespace DSAExperimentation.Tests.Mechanisms.RateLimiters;

// The token-bucket configurations, each running TokenBucketLimiterLawTests (the review of 2026-12-09): the bucket of
// tokens and GCRA's single theoretical arrival time.
public static partial class TokenBucketLimiterLaws
{
    /// <summary>The bucket of tokens with its partial-token remainder.</summary>
    public sealed class Bucket : TokenBucketLimiterLawTests<TokenBucketLimiter>
    {
        protected override TokenBucketLimiter Create(int burst, int unitsPerToken) => new(burst, unitsPerToken);
    }

    /// <summary>GCRA, one theoretical arrival time.</summary>
    public sealed class Gcra : TokenBucketLimiterLawTests<GcraLimiter>
    {
        protected override GcraLimiter Create(int burst, int unitsPerToken) => new(burst, unitsPerToken);
    }
}
