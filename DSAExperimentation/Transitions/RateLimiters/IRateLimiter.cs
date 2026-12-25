namespace DSAExperimentation.Transitions.RateLimiters;

// The rate-limiting relation at its broadest (the review of 2026-12-09, its rate-limiting interface): an event at a
// moment the caller names is admitted or refused, and time never runs backwards. Which events are admitted is each
// policy's own law - a sliding window bounds the count in every window (ISlidingWindowLimiter), a token bucket bounds a
// burst and an average rate (ITokenBucketLimiter) - so limiters held only to this contract are compared on what they
// admit and what it costs, never to one answer.
/// <summary>Admits or refuses events at caller-named moments.</summary>
public interface IRateLimiter
{
    /// <summary>Admits an event at a moment, or refuses it.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the event was admitted; false, recording nothing, when the policy refuses it.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    bool TryAdmit(int now);
}
