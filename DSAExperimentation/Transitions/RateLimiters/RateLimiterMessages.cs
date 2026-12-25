namespace DSAExperimentation.Transitions.RateLimiters;

/// <summary>The messages the rate limiter family's shared refusal carries.</summary>
internal static class RateLimiterMessages
{
    /// <summary>The refusal both configurations state when time runs backwards.</summary>
    internal const string TimeRunsBackwards = "Time must not run backwards.";
}
