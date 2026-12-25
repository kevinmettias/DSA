using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Timed;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class RateLimitPolicyDimensions() : FamilyDimensions(typeof(RateLimitPolicyConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("TokenBucketLimiter",
            Rung.FullySpecialized,
            "A token bucket refills tokens with elapsed time and admits while a token remains.",
            Bound(StrategyDimension.Identity, "events carry only an arrival moment", "arrival moments"),
            Bound(StrategyDimension.Storage, "bucket state holds tokens and last refill time", "token bucket state"),
            NotApplicable(StrategyDimension.Balance, "a token bucket holds no shape to balance"),
            Bound(StrategyDimension.Access, "one admission decision per event", "single decision per event"),
            Bound(StrategyDimension.Algebra, "the token bucket rate law fills and spends tokens", "token bucket rate law"),
            Bound(StrategyDimension.Workspace, "the bucket state is the storage", "bucket state"),
            Bound(StrategyDimension.Execution, "refill tokens then compare against one", "refill then compare")),
        Template("GcraLimiter",
            Rung.FullySpecialized,
            "The generic cell rate algorithm keeps one theoretical arrival time.",
            Bound(StrategyDimension.Identity, "events carry only an arrival moment", "arrival moments"),
            Bound(StrategyDimension.Storage, "one theoretical arrival time is the state", "theoretical arrival time"),
            NotApplicable(StrategyDimension.Balance, "GCRA state has no shape to balance"),
            Bound(StrategyDimension.Access, "one admission decision per event", "single decision per event"),
            Bound(StrategyDimension.Algebra, "the GCRA conformance interval decides admission", "gcra rate law"),
            Bound(StrategyDimension.Workspace, "the arrival-time scalar is the storage", "arrival time state"),
            Bound(StrategyDimension.Execution, "compare arrival time then advance it", "compare then advance")),
        Template("RunningTotalRingLimiter",
            Rung.Closed,
            "A ring of per-moment admission counts with a running total answers the sliding window.",
            Bound(StrategyDimension.Identity, "events carry only an arrival moment", "arrival moments"),
            Bound(StrategyDimension.Storage, "a ring of per-moment counts holds admissions", "ring of per-moment counts"),
            NotApplicable(StrategyDimension.Balance, "a ring buffer has no shape to balance"),
            Bound(StrategyDimension.Access, "the window's end moment is updated", "window end"),
            Bound(StrategyDimension.Algebra, "the sliding-window sum rule admits while total is below limit", "sliding-window sum rule"),
            Bound(StrategyDimension.Workspace, "the ring array is the storage", "ring array"),
            Bound(StrategyDimension.Execution, "subtract the expired slot and add the new count", "subtract expired and add new count")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Bucket", "TokenBucketLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "token bucket state"),
            Select(StrategyDimension.Access, "single decision per event"),
            Select(StrategyDimension.Algebra, "token bucket rate law"),
            Select(StrategyDimension.Workspace, "bucket state"),
            Select(StrategyDimension.Execution, "refill then compare")),
        Configure("Gcra", "GcraLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "theoretical arrival time"),
            Select(StrategyDimension.Access, "single decision per event"),
            Select(StrategyDimension.Algebra, "gcra rate law"),
            Select(StrategyDimension.Workspace, "arrival time state"),
            Select(StrategyDimension.Execution, "compare then advance")),
        Configure("SlidingWindow", "RunningTotalRingLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "ring of per-moment counts"),
            Select(StrategyDimension.Access, "window end"),
            Select(StrategyDimension.Algebra, "sliding-window sum rule"),
            Select(StrategyDimension.Workspace, "ring array"),
            Select(StrategyDimension.Execution, "subtract expired and add new count")),
    ];
}
