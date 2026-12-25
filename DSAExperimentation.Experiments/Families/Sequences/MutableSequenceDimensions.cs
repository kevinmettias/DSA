using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class MutableSequenceDimensions() : FamilyDimensions(typeof(MutableSequenceConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("MutableRandomAccessSequence",
            Rung.Closed,
            "A mutable random-access sequence over one of several storage layouts.",
            Bound(StrategyDimension.Identity, "integer values", "integer values"),
            Bound(StrategyDimension.Topology, "a linear index-addressable sequence", "linear index-addressable sequence"),
            Open(StrategyDimension.Storage, "the element storage layout", "fixed array", "dynamic array", "BCL list", "segmented blocks"),
            NotApplicable(StrategyDimension.Balance, "a sequence has no tree shape to balance"),
            Bound(StrategyDimension.Access, "index read and write", "index read and write"),
            NotApplicable(StrategyDimension.Algebra, "a random-access sequence has no algebraic combination"),
            Bound(StrategyDimension.Workspace, "element storage", "element storage"),
            Bound(StrategyDimension.Execution, "indexed access and segment shifts", "indexed access and segment shifts")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("OverArray", "MutableRandomAccessSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear index-addressable sequence"),
            Select(StrategyDimension.Storage, "fixed array"),
            Select(StrategyDimension.Access, "index read and write"),
            Select(StrategyDimension.Workspace, "element storage"),
            Select(StrategyDimension.Execution, "indexed access and segment shifts")),
        Configure("OverDynamicArray", "MutableRandomAccessSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear index-addressable sequence"),
            Select(StrategyDimension.Storage, "dynamic array"),
            Select(StrategyDimension.Access, "index read and write"),
            Select(StrategyDimension.Workspace, "element storage"),
            Select(StrategyDimension.Execution, "indexed access and segment shifts")),
        Configure("OverList", "MutableRandomAccessSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear index-addressable sequence"),
            Select(StrategyDimension.Storage, "BCL list"),
            Select(StrategyDimension.Access, "index read and write"),
            Select(StrategyDimension.Workspace, "element storage"),
            Select(StrategyDimension.Execution, "indexed access and segment shifts")),
        Configure("Segmented", "MutableRandomAccessSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear index-addressable sequence"),
            Select(StrategyDimension.Storage, "segmented blocks"),
            Select(StrategyDimension.Access, "index read and write"),
            Select(StrategyDimension.Workspace, "element storage"),
            Select(StrategyDimension.Execution, "indexed access and segment shifts")),
    ];
}
