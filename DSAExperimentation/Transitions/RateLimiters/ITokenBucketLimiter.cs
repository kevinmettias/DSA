namespace DSAExperimentation.Transitions.RateLimiters;

// The token-bucket policy as a contract of its own (the review of 2026-12-09): a burst of b and one token per T units
// of time. Two formulations answer it identically, which is why they share this contract and one law suite: the bucket,
// which starts full, gains a token for every T units while below b and nothing while full, and spends one per admission;
// and GCRA, which admits an event at t when t >= TAT - (b - 1) * T and then moves TAT to max(TAT, t) + T. A bucket that
// kept a partial token's progress while full would admit more - the defect TokenBucketLimiter had until 2026-12-09.
//
// Law: an event is admitted exactly when GCRA(T, (b - 1) * T) admits it; so any interval of length L holds at most
// b + floor(L / T) admissions.
/// <summary>A rate limiter that admits a burst and then one event per fixed interval, as a token bucket does.</summary>
public interface ITokenBucketLimiter : IRateLimiter;
