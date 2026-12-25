namespace DSAExperimentation.Transitions.RateLimiters;

// The review's expiration family (the architecture review of 2026-12-04) names "sliding-window
// counters, leases and rate limiters". This is the rate limiter's second configuration: a bucket of
// tokens that refills at a fixed rate - one token per so many units of time, up to a burst capacity -
// and an event spends a token. Where the sliding window forgets an event exactly one window later,
// the bucket remembers only a count, so a burst can be admitted at once and the average rate held
// afterwards - observably different behavior for the same admit script.
//
// Time is passed in, never read (§17.6c), and must not run backwards. The bucket starts full. The
// refill is integer arithmetic: whole tokens gained by elapsed units, with the remainder carried so a
// slow caller's fractional progress is not lost - while the bucket is below its burst. A refill the
// burst caps drops the remainder, since a full bucket earns nothing. Until 2026-12-09 it kept it, so
// after an idle spell the next token came early and a span could admit more than the burst plus the
// rate; the bucket now answers exactly as GcraLimiter (ITokenBucketLimiter).
/// <summary>A rate limiter that spends one token per event and refills a fraction of a token per time unit.</summary>
/// <param name="burst">How many tokens the bucket holds, at least 1: the largest burst admitted at once.</param>
/// <param name="unitsPerToken">How many time units refill one token, at least 1.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="burst"/> or <paramref name="unitsPerToken"/> is below 1.</exception>
public sealed class TokenBucketLimiter(int burst, int unitsPerToken) : ITokenBucketLimiter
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

    /// <inheritdoc/>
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

    // Whole tokens for every unitsPerToken units elapsed. Below the burst the remainder stays, so a
    // caller that polls more often than a token takes still earns one on schedule; when the burst caps
    // the refill the remainder goes, since a full bucket earns nothing. The elapsed span is computed in
    // long so a jump across the whole int range still refills.
    private void Refill(int now)
    {
        var total = _unitsTowardsToken + (long)now - _latest;
        var gained = total / _unitsPerToken;
        _unitsTowardsToken = (int)(total % _unitsPerToken);

        if (_tokens + gained >= _burst)
        {
            (_tokens, _unitsTowardsToken) = (_burst, 0);
            return;
        }

        _tokens += (int)gained;
    }
}
