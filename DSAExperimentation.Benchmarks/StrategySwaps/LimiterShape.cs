namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The two corners of the sliding-window tradeoff the limiter experiment runs at (program S): a short window with a
// large limit, which the ring's few slots suit, and a long window with a small limit, which the log's few moments suit.
/// <summary>The window length and limit a sliding-window workload runs at.</summary>
public enum LimiterShape
{
    /// <summary>A window of 16 moments admitting up to 1,024 requests.</summary>
    ShortWindowLargeLimit,

    /// <summary>A window of 4,096 moments admitting up to 16 requests.</summary>
    LongWindowSmallLimit,
}
