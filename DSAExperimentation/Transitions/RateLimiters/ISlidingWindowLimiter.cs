namespace DSAExperimentation.Transitions.RateLimiters;

// The sliding-window rule as a substitution boundary (program S): at most a fixed number of admissions in any window of
// a fixed length, counted at moments the caller names. The ring of per-moment slots and the log of admission moments
// enforce the same rule at opposite costs - the ring O(window) a decision and in memory, the log amortized O(1) a
// decision and O(limit) in memory - and stood under no shared contract, so nothing could measure the tradeoff their
// comments describe. It refines IRateLimiter, the relation every policy shares; the token bucket enforces a different
// rule under ITokenBucketLimiter, and the two policies compare under IRateLimiter on what they admit.
//
// Laws: an event at now is admitted exactly when fewer than the limit admissions lie in (now - window, now], an admission
// leaving the window exactly one window after its moment; a time earlier than one already named is refused.
/// <summary>Admits at most a fixed number of events in any window of a fixed length.</summary>
public interface ISlidingWindowLimiter : IRateLimiter;
