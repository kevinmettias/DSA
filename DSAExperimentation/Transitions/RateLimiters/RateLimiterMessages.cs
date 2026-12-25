namespace DSAExperimentation.Transitions.RateLimiters;

/// <summary>What more than one rate limiter says when it refuses.</summary>
internal static class RateLimiterMessages
{
    /// <summary>The refusal of every sliding-window limiter given a window of no length.</summary>
    internal const string WindowTooShort = "A window must be at least one unit long.";
}
