using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class MergeSortSequenceDimensions() : FamilyDimensions(typeof(MergeSortSequenceConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("MergeSortSequence",
            Rung.Closed,
            "Merge sort over an array overload or a mutable random-access sequence storage layout.",
            Bound(StrategyDimension.Identity, "integer values", "integer values"),
            Bound(StrategyDimension.Topology, "a linear sequence", "linear sequence"),
            Open(StrategyDimension.Storage, "the sort storage", "direct array overload", "fixed array", "dynamic array", "BCL list", "segmented blocks"),
            NotApplicable(StrategyDimension.Balance, "a sequence has no tree shape to balance"),
            Open(StrategyDimension.Access, "the copy or index access into storage", "array direct copy", "sequence index access"),
            Bound(StrategyDimension.Algebra, "merge sort order", "merge sort order"),
            Open(StrategyDimension.Workspace, "the sort workspace", "array overload storage", "sequence storage"),
            Bound(StrategyDimension.Execution, "merge sort", "merge sort")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ArrayDirect", "MergeSortSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "direct array overload"),
            Select(StrategyDimension.Access, "array direct copy"),
            Select(StrategyDimension.Algebra, "merge sort order"),
            Select(StrategyDimension.Workspace, "array overload storage"),
            Select(StrategyDimension.Execution, "merge sort")),
        Configure("ArraySequence", "MergeSortSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "fixed array"),
            Select(StrategyDimension.Access, "sequence index access"),
            Select(StrategyDimension.Algebra, "merge sort order"),
            Select(StrategyDimension.Workspace, "sequence storage"),
            Select(StrategyDimension.Execution, "merge sort")),
        Configure("DynamicArraySequence", "MergeSortSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "dynamic array"),
            Select(StrategyDimension.Access, "sequence index access"),
            Select(StrategyDimension.Algebra, "merge sort order"),
            Select(StrategyDimension.Workspace, "sequence storage"),
            Select(StrategyDimension.Execution, "merge sort")),
        Configure("ListSequence", "MergeSortSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "BCL list"),
            Select(StrategyDimension.Access, "sequence index access"),
            Select(StrategyDimension.Algebra, "merge sort order"),
            Select(StrategyDimension.Workspace, "sequence storage"),
            Select(StrategyDimension.Execution, "merge sort")),
        Configure("SegmentedSequence", "MergeSortSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence"),
            Select(StrategyDimension.Storage, "segmented blocks"),
            Select(StrategyDimension.Access, "sequence index access"),
            Select(StrategyDimension.Algebra, "merge sort order"),
            Select(StrategyDimension.Workspace, "sequence storage"),
            Select(StrategyDimension.Execution, "merge sort")),
    ];
}
