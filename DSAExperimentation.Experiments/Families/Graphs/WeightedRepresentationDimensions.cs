using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class WeightedRepresentationDimensions() : FamilyDimensions(typeof(WeightedRepresentationConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("WeightedRepresentation",
            Rung.Closed,
            "A minimum spanning forest over a weighted graph through a storage layout and a forest algorithm.",
            Bound(StrategyDimension.Identity, "integer vertices", "integer vertices"),
            Bound(StrategyDimension.Topology, "a weighted undirected graph", "weighted undirected graph"),
            Open(StrategyDimension.Storage, "the weighted edge storage layout", "adjacency array of weighted lists", "compressed weighted runs"),
            NotApplicable(StrategyDimension.Balance, "a graph has no tree shape to balance"),
            Open(StrategyDimension.Access, "weighted neighbors are reached through the layout", "weighted list iteration", "compressed weighted range iteration"),
            Open(StrategyDimension.Algebra, "the forest algorithm", "Kruskal edge sorting", "Prim cut relaxation"),
            Bound(StrategyDimension.Workspace, "the spanning forest", "minimum spanning forest"),
            Bound(StrategyDimension.Execution, "minimum spanning forest construction", "minimum spanning forest construction")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("KruskalOverAdjacencyArray", "WeightedRepresentation",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted undirected graph"),
            Select(StrategyDimension.Storage, "adjacency array of weighted lists"),
            Select(StrategyDimension.Access, "weighted list iteration"),
            Select(StrategyDimension.Algebra, "Kruskal edge sorting"),
            Select(StrategyDimension.Workspace, "minimum spanning forest"),
            Select(StrategyDimension.Execution, "minimum spanning forest construction")),
        Configure("KruskalOverCompressed", "WeightedRepresentation",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted undirected graph"),
            Select(StrategyDimension.Storage, "compressed weighted runs"),
            Select(StrategyDimension.Access, "compressed weighted range iteration"),
            Select(StrategyDimension.Algebra, "Kruskal edge sorting"),
            Select(StrategyDimension.Workspace, "minimum spanning forest"),
            Select(StrategyDimension.Execution, "minimum spanning forest construction")),
        Configure("PrimOverAdjacencyArray", "WeightedRepresentation",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted undirected graph"),
            Select(StrategyDimension.Storage, "adjacency array of weighted lists"),
            Select(StrategyDimension.Access, "weighted list iteration"),
            Select(StrategyDimension.Algebra, "Prim cut relaxation"),
            Select(StrategyDimension.Workspace, "minimum spanning forest"),
            Select(StrategyDimension.Execution, "minimum spanning forest construction")),
        Configure("PrimOverCompressed", "WeightedRepresentation",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted undirected graph"),
            Select(StrategyDimension.Storage, "compressed weighted runs"),
            Select(StrategyDimension.Access, "compressed weighted range iteration"),
            Select(StrategyDimension.Algebra, "Prim cut relaxation"),
            Select(StrategyDimension.Workspace, "minimum spanning forest"),
            Select(StrategyDimension.Execution, "minimum spanning forest construction")),
    ];
}
