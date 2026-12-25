using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class BufferCapacityDimensions() : FamilyDimensions(typeof(BufferCapacityConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("CircularBufferChurn",
            Rung.Closed,
            "A churn through a circular buffer whose capacity is unbounded or bounded with headroom.",
            Bound(StrategyDimension.Identity, "integer churn steps", "integer churn steps"),
            Bound(StrategyDimension.Topology, "a circular buffer ring", "circular buffer ring"),
            Bound(StrategyDimension.Storage, "a ring of slots", "ring of slots"),
            NotApplicable(StrategyDimension.Balance, "a buffer ring is never balanced"),
            Bound(StrategyDimension.Access, "back and front ends", "back and front ends"),
            NotApplicable(StrategyDimension.Algebra, "the churn applies no algebraic combination"),
            Open(StrategyDimension.Workspace, "the capacity policy of the ring", "unbounded ring", "bounded ring"),
            Bound(StrategyDimension.Execution, "churn push and pop", "churn push and pop")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("Unbounded", "CircularBufferChurn",
            Select(StrategyDimension.Identity, "integer churn steps"),
            Select(StrategyDimension.Topology, "circular buffer ring"),
            Select(StrategyDimension.Storage, "ring of slots"),
            Select(StrategyDimension.Access, "back and front ends"),
            Select(StrategyDimension.Workspace, "unbounded ring"),
            Select(StrategyDimension.Execution, "churn push and pop")),
        Configure("Bounded", "CircularBufferChurn",
            Select(StrategyDimension.Identity, "integer churn steps"),
            Select(StrategyDimension.Topology, "circular buffer ring"),
            Select(StrategyDimension.Storage, "ring of slots"),
            Select(StrategyDimension.Access, "back and front ends"),
            Select(StrategyDimension.Workspace, "bounded ring"),
            Select(StrategyDimension.Execution, "churn push and pop")),
    ];
}
