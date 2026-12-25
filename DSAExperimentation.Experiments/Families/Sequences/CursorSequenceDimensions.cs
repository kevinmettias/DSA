using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class CursorSequenceDimensions() : FamilyDimensions(typeof(CursorSequenceConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("CursorSequence",
            Rung.Closed,
            "An editable linear sequence whose storage backs a cursor at a position.",
            Bound(StrategyDimension.Identity, "integer values", "integer values"),
            Bound(StrategyDimension.Topology, "a linear sequence with a cursor", "linear sequence with a cursor"),
            Open(StrategyDimension.Storage, "the sequence storage", "two stacks", "indexed array store", "gap buffer"),
            NotApplicable(StrategyDimension.Balance, "a sequence has no tree shape to balance"),
            Bound(StrategyDimension.Access, "cursor insert and delete at position", "cursor insert and delete at position"),
            NotApplicable(StrategyDimension.Algebra, "sequence editing combines no elements"),
            Bound(StrategyDimension.Workspace, "cursor position and storage halves", "cursor position and storage halves"),
            Bound(StrategyDimension.Execution, "cursor edit session", "cursor edit session")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("TwoStacks", "CursorSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence with a cursor"),
            Select(StrategyDimension.Storage, "two stacks"),
            Select(StrategyDimension.Access, "cursor insert and delete at position"),
            Select(StrategyDimension.Workspace, "cursor position and storage halves"),
            Select(StrategyDimension.Execution, "cursor edit session")),
        Configure("Indexed", "CursorSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence with a cursor"),
            Select(StrategyDimension.Storage, "indexed array store"),
            Select(StrategyDimension.Access, "cursor insert and delete at position"),
            Select(StrategyDimension.Workspace, "cursor position and storage halves"),
            Select(StrategyDimension.Execution, "cursor edit session")),
        Configure("GapBuffer", "CursorSequence",
            Select(StrategyDimension.Identity, "integer values"),
            Select(StrategyDimension.Topology, "linear sequence with a cursor"),
            Select(StrategyDimension.Storage, "gap buffer"),
            Select(StrategyDimension.Access, "cursor insert and delete at position"),
            Select(StrategyDimension.Workspace, "cursor position and storage halves"),
            Select(StrategyDimension.Execution, "cursor edit session")),
    ];
}
