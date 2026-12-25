using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class BoundedDequeDimensions() : FamilyDimensions(typeof(BoundedDequeConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("BoundedDeque",
            Rung.Closed,
            "A fixed array of exactly the derived capacity with head and tail indices.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one fixed array of exactly the capacity", "fixed array of capacity"),
            NotApplicable(StrategyDimension.Balance, "a bounded deque has no balancing policy; both ends are fixed buffer positions"),
            Bound(StrategyDimension.Access, "both ends are reachable", "both ends"),
            Bound(StrategyDimension.Workspace, "the fixed array is the storage", "fixed array"),
            Bound(StrategyDimension.Execution, "ring arithmetic over the derived capacity", "ring arithmetic over derived capacity")),
        Template("CappedDeque",
            Rung.StaticallyComposed,
            "Wraps any deque with a capacity, refusing a push once full and forwarding reads and removals.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "any deque realization can hold the items", "circular deque", "two-stack deque", "block deque", "linked deque", "shifting deque"),
            NotApplicable(StrategyDimension.Balance, "a bounded deque has no balancing policy; the cap only refuses past capacity"),
            Bound(StrategyDimension.Access, "both ends are reachable through the wrapped deque", "both ends"),
            Bound(StrategyDimension.Workspace, "the wrapped deque owns the storage", "wrapped deque storage"),
            Bound(StrategyDimension.Execution, "check the cap then forward the deque operation", "cap check then forward to wrapped deque")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("FixedArray", "BoundedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "fixed array of capacity"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "fixed array"),
            Select(StrategyDimension.Execution, "ring arithmetic over derived capacity")),
        Configure("CappedCircular", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure("CappedTwoStacks", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two-stack deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure("CappedBlocks", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "block deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure("CappedLinked", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
        Configure("CappedShifting", "CappedDeque",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "shifting deque"),
            Select(StrategyDimension.Access, "both ends"),
            Select(StrategyDimension.Workspace, "wrapped deque storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped deque")),
    ];
}
