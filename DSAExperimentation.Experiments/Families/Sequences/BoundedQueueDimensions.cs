using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class BoundedQueueDimensions() : FamilyDimensions(typeof(BoundedQueueConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("BoundedQueue",
            Rung.Closed,
            "A fixed array of exactly the derived capacity with front and tail indices.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "one fixed array of exactly the capacity", "fixed array of capacity"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue has no balancing policy; its order is fixed FIFO"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "the fixed array is the storage", "fixed array"),
            Bound(StrategyDimension.Execution, "ring arithmetic over the derived capacity", "ring arithmetic over derived capacity")),
        Template("BoundedDequeAsBoundedQueue",
            Rung.Closed,
            "Restricts a bounded deque to its back for insertion and its front for removal.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Bound(StrategyDimension.Storage, "the bounded deque's fixed array holds the items", "bounded deque fixed array"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue has no balancing policy; its order is fixed FIFO"),
            Bound(StrategyDimension.Access, "only the front and back are reachable", "front and back only"),
            Bound(StrategyDimension.Workspace, "the bounded deque owns the storage", "bounded deque storage"),
            Bound(StrategyDimension.Execution, "forward enqueue to the back and dequeue to the front", "forward to deque ends")),
        Template("CappedQueue",
            Rung.StaticallyComposed,
            "Wraps any queue with a capacity, refusing an enqueue once full and forwarding reads and removals.",
            Bound(StrategyDimension.Identity, "items are int values", "integer values"),
            Open(StrategyDimension.Storage, "any queue realization can hold the items", "circular queue", "linked queue", "two-stack deque"),
            NotApplicable(StrategyDimension.Balance, "a bounded queue has no balancing policy; the cap only refuses past capacity"),
            Bound(StrategyDimension.Access, "only the front and back are reachable through the wrapped queue", "front and back only"),
            Bound(StrategyDimension.Workspace, "the wrapped queue owns the storage", "wrapped queue storage"),
            Bound(StrategyDimension.Execution, "check the cap then forward the queue operation", "cap check then forward to wrapped queue")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("FixedArray", "BoundedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "fixed array of capacity"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "fixed array"),
            Select(StrategyDimension.Execution, "ring arithmetic over derived capacity")),
        Configure("FixedArrayDeque", "BoundedDequeAsBoundedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "bounded deque fixed array"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "bounded deque storage"),
            Select(StrategyDimension.Execution, "forward to deque ends")),
        Configure("CappedCircular", "CappedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "circular queue"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "wrapped queue storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped queue")),
        Configure("CappedLinked", "CappedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "linked queue"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "wrapped queue storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped queue")),
        Configure("CappedTwoStacks", "CappedQueue",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Storage, "two-stack deque"),
            Select(StrategyDimension.Access, "front and back only"),
            Select(StrategyDimension.Workspace, "wrapped queue storage"),
            Select(StrategyDimension.Execution, "cap check then forward to wrapped queue")),
    ];
}
