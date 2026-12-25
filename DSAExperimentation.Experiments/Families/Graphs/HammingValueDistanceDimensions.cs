using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class HammingValueDistanceDimensions() : FamilyDimensions(typeof(HammingValueDistanceConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("HammingValueDistance",
            Rung.Closed,
            "Breadth-first distance walk over words linked by one-letter mutations.",
            Open(StrategyDimension.Identity, "words are reference nodes or value vertices", "reference nodes", "value vertices"),
            Bound(StrategyDimension.Topology, "the word graph connects Hamming-neighbor words", "word graph under Hamming distance"),
            Bound(StrategyDimension.Storage, "the word set and neighbor lists hold the graph", "word set and neighbor lists"),
            NotApplicable(StrategyDimension.Balance, "a word graph has no tree shape to balance"),
            Bound(StrategyDimension.Access, "neighbors are one-letter mutations", "one-letter mutation neighbors"),
            Bound(StrategyDimension.Algebra, "Hamming distance measures the mutation", "Hamming distance"),
            Bound(StrategyDimension.Workspace, "the distance map is the workspace", "distance map"),
            Bound(StrategyDimension.Execution, "breadth-first walk over mutation neighbors", "breadth-first mutation walk")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ReferenceNode", "HammingValueDistance",
            Select(StrategyDimension.Identity, "reference nodes"),
            Select(StrategyDimension.Topology, "word graph under Hamming distance"),
            Select(StrategyDimension.Storage, "word set and neighbor lists"),
            Select(StrategyDimension.Access, "one-letter mutation neighbors"),
            Select(StrategyDimension.Algebra, "Hamming distance"),
            Select(StrategyDimension.Workspace, "distance map"),
            Select(StrategyDimension.Execution, "breadth-first mutation walk")),
        Configure("ValueVertex", "HammingValueDistance",
            Select(StrategyDimension.Identity, "value vertices"),
            Select(StrategyDimension.Topology, "word graph under Hamming distance"),
            Select(StrategyDimension.Storage, "word set and neighbor lists"),
            Select(StrategyDimension.Access, "one-letter mutation neighbors"),
            Select(StrategyDimension.Algebra, "Hamming distance"),
            Select(StrategyDimension.Workspace, "distance map"),
            Select(StrategyDimension.Execution, "breadth-first mutation walk")),
    ];
}
