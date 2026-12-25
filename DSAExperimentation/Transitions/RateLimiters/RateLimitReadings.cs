namespace DSAExperimentation.Transitions.RateLimiters;

// The consumer the rate-limiting contracts are written for (program S), kept beside the mechanisms because the
// Algorithms tier may not read Mechanisms: a stream of request moments replayed through any limiter, each request's
// admission answered - written once against IRateLimiter, so it runs unchanged over the sliding-window arms, which
// answer alike, and over the token-bucket arms, which answer alike among themselves and differently from the windows.
/// <summary>Readings of a request stream that rely on the rate-limiting contract alone.</summary>
public static class RateLimitReadings
{
    /// <summary>Whether each request was admitted, the requests replayed in order.</summary>
    /// <typeparam name="TLimiter">The limiter, fresh, which the requests pass through.</typeparam>
    /// <param name="limiter">The limiter.</param>
    /// <param name="moments">Each request's moment, nondecreasing.</param>
    /// <returns>One answer per request.</returns>
    public static bool[] AdmittedOf<TLimiter>(TLimiter limiter, IReadOnlyList<int> moments)
        where TLimiter : IRateLimiter
    {
        ArgumentNullException.ThrowIfNull(moments);

        return [.. moments.Select(limiter.TryAdmit)];
    }
}
