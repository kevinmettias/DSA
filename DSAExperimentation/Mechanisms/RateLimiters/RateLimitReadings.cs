namespace DSAExperimentation.Mechanisms.RateLimiters;

// The consumer the sliding-window contract is written for (program S), kept beside the mechanisms because the Algorithms
// tier may not read Mechanisms: a stream of request moments replayed through any sliding-window limiter, each request's
// admission answered - written once against ISlidingWindowLimiter and run unchanged over the ring of slots and the log
// in any bounded queue.
/// <summary>Readings of a request stream that rely on the sliding-window contract alone.</summary>
public static class RateLimitReadings
{
    /// <summary>Whether each request was admitted, the requests replayed in order.</summary>
    /// <typeparam name="TLimiter">The limiter, fresh, which the requests pass through.</typeparam>
    /// <param name="limiter">The limiter.</param>
    /// <param name="moments">Each request's moment, nondecreasing.</param>
    /// <returns>One answer per request.</returns>
    public static bool[] AdmittedOf<TLimiter>(TLimiter limiter, IReadOnlyList<int> moments)
        where TLimiter : ISlidingWindowLimiter
    {
        ArgumentNullException.ThrowIfNull(moments);

        return [.. moments.Select(limiter.TryAdmit)];
    }
}
