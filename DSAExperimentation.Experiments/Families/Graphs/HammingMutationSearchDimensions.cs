using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class HammingMutationSearchDimensions() : FamilyDimensions(typeof(HammingMutationSearchConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("HammingMutationSearch",
            Rung.Closed,
            "A breadth-first mutation walk over a word graph identified by reference words or value ranks.",
            Open(StrategyDimension.Identity, "words are reference nodes or ranked value vertices", "reference words", "value vertex ranks"),
            Bound(StrategyDimension.Topology, "a word graph under Hamming distance", "word graph under Hamming distance"),
            Bound(StrategyDimension.Storage, "the allowed word set holds the graph", "allowed word set"),
            NotApplicable(StrategyDimension.Balance, "a word graph has no tree shape to balance"),
            Bound(StrategyDimension.Access, "neighbors are one-letter mutations", "one-letter mutation neighbors"),
            Bound(StrategyDimension.Algebra, "Hamming distance measures the mutation", "Hamming distance"),
            Bound(StrategyDimension.Workspace, "the visited set and distance map", "visited set and distance map"),
            Bound(StrategyDimension.Execution, "breadth-first mutation walk", "breadth-first mutation walk")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ReferenceSearch", "HammingMutationSearch",
            Select(StrategyDimension.Identity, "reference words"),
            Select(StrategyDimension.Topology, "word graph under Hamming distance"),
            Select(StrategyDimension.Storage, "allowed word set"),
            Select(StrategyDimension.Access, "one-letter mutation neighbors"),
            Select(StrategyDimension.Algebra, "Hamming distance"),
            Select(StrategyDimension.Workspace, "visited set and distance map"),
            Select(StrategyDimension.Execution, "breadth-first mutation walk")),
        Configure("ValueVertex", "HammingMutationSearch",
            Select(StrategyDimension.Identity, "value vertex ranks"),
            Select(StrategyDimension.Topology, "word graph under Hamming distance"),
            Select(StrategyDimension.Storage, "allowed word set"),
            Select(StrategyDimension.Access, "one-letter mutation neighbors"),
            Select(StrategyDimension.Algebra, "Hamming distance"),
            Select(StrategyDimension.Workspace, "visited set and distance map"),
            Select(StrategyDimension.Execution, "breadth-first mutation walk")),
    ];
}
