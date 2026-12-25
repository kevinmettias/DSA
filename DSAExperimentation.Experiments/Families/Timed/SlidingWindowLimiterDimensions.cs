using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Timed;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class SlidingWindowLimiterDimensions() : FamilyDimensions(typeof(SlidingWindowLimiterConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("SlidingWindowLimiter",
            Rung.FullySpecialized,
            "A ring of per-moment slots maintains the count inside the sliding window.",
            Bound(StrategyDimension.Identity, "events carry only an arrival moment", "arrival moments"),
            Bound(StrategyDimension.Storage, "a ring of per-moment slots holds admissions", "ring of per-moment slots"),
            NotApplicable(StrategyDimension.Balance, "a ring buffer has no shape to balance"),
            Bound(StrategyDimension.Access, "the window's end moment is updated", "window end"),
            Bound(StrategyDimension.Algebra, "the sliding-window count admits while below limit", "sliding-window sum"),
            Bound(StrategyDimension.Workspace, "the ring array is the storage", "ring array"),
            Bound(StrategyDimension.Execution, "expire old slots and add the event", "expire old slots and add event")),
        Template("RunningTotalRingLimiter",
            Rung.Closed,
            "A ring of per-moment counts with a running total maintains the sliding-window count.",
            Bound(StrategyDimension.Identity, "events carry only an arrival moment", "arrival moments"),
            Bound(StrategyDimension.Storage, "a ring of per-moment counts holds admissions", "ring of per-moment counts"),
            NotApplicable(StrategyDimension.Balance, "a ring buffer has no shape to balance"),
            Bound(StrategyDimension.Access, "the window's end moment is updated", "window end"),
            Bound(StrategyDimension.Algebra, "the sliding-window sum rule admits while total is below limit", "sliding-window sum"),
            Bound(StrategyDimension.Workspace, "the ring array is the storage", "ring array"),
            Bound(StrategyDimension.Execution, "subtract the expired slot and add the new count", "subtract expired and add new count")),
        Template("SlidingWindowLogLimiter",
            Rung.StaticallyComposed,
            "Keeps admission moments in any injected bounded queue, expiring from the front.",
            Bound(StrategyDimension.Identity, "events carry only an arrival moment", "arrival moments"),
            Open(StrategyDimension.Storage, "the admission moments live in the injected bounded queue", "bounded queue fixed array", "bounded deque", "capped linked queue"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue owns its shape; the limiter adds no balancing policy"),
            Bound(StrategyDimension.Access, "the oldest admission is read from the queue front", "oldest admission front"),
            Bound(StrategyDimension.Algebra, "the window log rule admits while the queue has room after expiry", "window log rule"),
            Bound(StrategyDimension.Workspace, "the injected bounded queue owns the storage", "injected bounded queue"),
            Bound(StrategyDimension.Execution, "peek and dequeue expired moments, then enqueue the admission", "expire front then enqueue")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Ring", "SlidingWindowLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "ring of per-moment slots"),
            Select(StrategyDimension.Access, "window end"),
            Select(StrategyDimension.Algebra, "sliding-window sum"),
            Select(StrategyDimension.Workspace, "ring array"),
            Select(StrategyDimension.Execution, "expire old slots and add event")),
        Configure("RunningTotalRing", "RunningTotalRingLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "ring of per-moment counts"),
            Select(StrategyDimension.Access, "window end"),
            Select(StrategyDimension.Algebra, "sliding-window sum"),
            Select(StrategyDimension.Workspace, "ring array"),
            Select(StrategyDimension.Execution, "subtract expired and add new count")),
        Configure("LogInFixedArray", "SlidingWindowLogLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "bounded queue fixed array"),
            Select(StrategyDimension.Access, "oldest admission front"),
            Select(StrategyDimension.Algebra, "window log rule"),
            Select(StrategyDimension.Workspace, "injected bounded queue"),
            Select(StrategyDimension.Execution, "expire front then enqueue")),
        Configure("LogInBoundedDeque", "SlidingWindowLogLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "bounded deque"),
            Select(StrategyDimension.Access, "oldest admission front"),
            Select(StrategyDimension.Algebra, "window log rule"),
            Select(StrategyDimension.Workspace, "injected bounded queue"),
            Select(StrategyDimension.Execution, "expire front then enqueue")),
        Configure("LogInCappedLinkedQueue", "SlidingWindowLogLimiter",
            Select(StrategyDimension.Identity, "arrival moments"),
            Select(StrategyDimension.Storage, "capped linked queue"),
            Select(StrategyDimension.Access, "oldest admission front"),
            Select(StrategyDimension.Algebra, "window log rule"),
            Select(StrategyDimension.Workspace, "injected bounded queue"),
            Select(StrategyDimension.Execution, "expire front then enqueue")),
    ];
}
