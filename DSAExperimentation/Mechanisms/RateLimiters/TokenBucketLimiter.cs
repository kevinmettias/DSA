namespace DSAExperimentation.Mechanisms.RateLimiters;

// The review's expiration family (the architecture review of 2026-12-04) names "sliding-window
// counters, leases and rate limiters". This is the rate limiter's second configuration: a bucket of
// tokens that refills at a fixed rate - one token per so many units of time, up to a burst capacity -
// and an event spends a token. Where the sliding window forgets an event exactly one window later,
// the bucket remembers only a count, so a burst can be admitted at once and the average rate held
// afterwards - observably different behavior for the same admit script.
//
// Time is passed in, never read (§17.6c), and must not run backwards. The bucket starts full. The
// refill is integer arithmetic: whole tokens gained by elapsed units, with the remainder carried so a
// slow caller's fractional progress is not lost.
/// <summary>A rate limiter that spends one token per event and refills a fraction of a token per time unit.</summary>
/// <param name="burst">How many tokens the bucket holds, at least 1: the largest burst admitted at once.</param>
/// <param name="unitsPerToken">How many time units refill one token, at least 1.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="burst"/> or <paramref name="unitsPerToken"/> is below 1.</exception>
public sealed class TokenBucketLimiter(int burst, int unitsPerToken)
{
    private const string BurstMessage = "A bucket must hold at least one token.";
    private const string RefillMessage = "A token must take at least one time unit to refill.";

    private readonly int _burst = burst >= 1 ? burst : throw new ArgumentOutOfRangeException(nameof(burst), burst, BurstMessage);
    private readonly int _unitsPerToken = unitsPerToken >= 1
        ? unitsPerToken
        : throw new ArgumentOutOfRangeException(nameof(unitsPerToken), unitsPerToken, RefillMessage);

    private int _tokens = burst;
    private int _unitsTowardsToken;
    private int _latest;
    private bool _started;

    /// <summary>Spends a token at a named moment when the bucket holds one.</summary>
    /// <param name="now">The current time, no earlier than any time named before.</param>
    /// <returns>true when the event was admitted; false, changing nothing, when no token was left.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="now"/> is earlier than a time named before.</exception>
    public bool TryAdmit(int now)
    {
        if (_started && now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, RateLimiterMessages.TimeRunsBackwards);
        }

        if (_started)
        {
            Refill(now);
        }

        _started = true;
        _latest = now;

        if (_tokens == 0)
        {
            return false;
        }

        _tokens--;
        return true;
    }

    // Whole tokens for every unitsPerToken units elapsed, capped at the burst; the remainder stays so
    // a caller that polls more often than a token takes still earns one on schedule. The elapsed span
    // is computed in long so a jump across the whole int range still refills.
    private void Refill(int now)
    {
        var total = _unitsTowardsToken + (long)now - _latest;
        var gained = total / _unitsPerToken;
        _unitsTowardsToken = (int)(total % _unitsPerToken);

        if (gained > 0)
        {
            _tokens = (int)Math.Min(_burst, _tokens + gained);
        }
    }
}
