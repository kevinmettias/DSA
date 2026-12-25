namespace DSAExperimentation.Transitions.RateLimiters;

// The token-bucket policy by virtual scheduling (program S; the review of 2026-12-09, its rate-limiting interface): GCRA
// keeps one number, the theoretical arrival time of the next conforming event, where the bucket keeps a token count, a
// partial token's progress and the last moment. An event at t conforms when it comes no more than the burst's tolerance,
// (burst - 1) * unitsPerToken, ahead of that time; admitting it moves the time to max(TAT, t) + unitsPerToken. It answers
// exactly as the bucket does (ITokenBucketLimiter), so the two compare on state and cost alone. Times are long, so no
// int moment overflows the schedule.
/// <summary>A token-bucket rate limiter kept as one theoretical arrival time.</summary>
public sealed class GcraLimiter : ITokenBucketLimiter
{
    private const string BurstMessage = "A burst must admit at least one event.";
    private const string RefillMessage = "An event must take at least one time unit to earn back.";

    private readonly long _unitsPerToken;
    private readonly long _tolerance;
    private long _theoreticalArrival;
    private int _latest;
    private bool _started;

    /// <summary>Creates a limiter that admits a burst at once and then one event per interval.</summary>
    /// <param name="burst">The most events admitted at once, at least 1.</param>
    /// <param name="unitsPerToken">How many time units earn one more admission, at least 1.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="burst"/> or <paramref name="unitsPerToken"/> is below 1.</exception>
    public GcraLimiter(int burst, int unitsPerToken)
    {
        if (burst < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(burst), burst, BurstMessage);
        }

        if (unitsPerToken < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(unitsPerToken), unitsPerToken, RefillMessage);
        }

        (_unitsPerToken, _tolerance) = (unitsPerToken, (long)(burst - 1) * unitsPerToken);
    }

    /// <inheritdoc/>
    public bool TryAdmit(int now)
    {
        if (_started && now < _latest)
        {
            throw new ArgumentOutOfRangeException(nameof(now), now, RateLimiterMessages.TimeRunsBackwards);
        }

        var arrival = _started ? _theoreticalArrival : now;
        (_latest, _started) = (now, true);

        if (now < arrival - _tolerance)
        {
            return false;
        }

        _theoreticalArrival = Math.Max(arrival, now) + _unitsPerToken;
        return true;
    }
}
