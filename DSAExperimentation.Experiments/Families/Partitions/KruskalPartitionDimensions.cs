using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Partitions;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class KruskalPartitionDimensions() : FamilyDimensions(typeof(KruskalPartitionConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("KruskalPartition",
            Rung.Closed,
            "Kruskal edge filtering over a partition held as set arrays, union-find forest, labels or reachability.",
            Bound(StrategyDimension.Identity, "integer vertices", "integer vertices"),
            Bound(StrategyDimension.Topology, "a partition of vertices", "partition of vertices"),
            Open(StrategyDimension.Storage, "the partition storage", "disjoint set arrays", "union-find forest", "single-array signed-size forest", "label array", "reachability graph"),
            NotApplicable(StrategyDimension.Balance, "a partition has no tree shape to balance"),
            Open(StrategyDimension.Access, "the set membership query", "find with path compression", "find with path halving", "naive find", "quick-find lookup", "reachability query"),
            Bound(StrategyDimension.Algebra, "union of sets", "union of sets"),
            Open(StrategyDimension.Workspace, "the partition's derived state", "parent and rank arrays", "parent and size arrays", "parent pointers", "label per element", "adjacency sets"),
            Bound(StrategyDimension.Execution, "Kruskal edge filtering", "Kruskal edge filtering")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("StandardDisjointSet", "KruskalPartition",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "partition of vertices"),
            Select(StrategyDimension.Storage, "disjoint set arrays"),
            Select(StrategyDimension.Access, "find with path compression"),
            Select(StrategyDimension.Algebra, "union of sets"),
            Select(StrategyDimension.Workspace, "parent and rank arrays"),
            Select(StrategyDimension.Execution, "Kruskal edge filtering")),
        Configure("ForestBySizeHalved", "KruskalPartition",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "partition of vertices"),
            Select(StrategyDimension.Storage, "union-find forest"),
            Select(StrategyDimension.Access, "find with path halving"),
            Select(StrategyDimension.Algebra, "union of sets"),
            Select(StrategyDimension.Workspace, "parent and size arrays"),
            Select(StrategyDimension.Execution, "Kruskal edge filtering")),
        Configure("ForestNaiveUncompressed", "KruskalPartition",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "partition of vertices"),
            Select(StrategyDimension.Storage, "union-find forest"),
            Select(StrategyDimension.Access, "naive find"),
            Select(StrategyDimension.Algebra, "union of sets"),
            Select(StrategyDimension.Workspace, "parent pointers"),
            Select(StrategyDimension.Execution, "Kruskal edge filtering")),
        Configure("SignedSizes", "KruskalPartition",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "partition of vertices"),
            Select(StrategyDimension.Storage, "single-array signed-size forest"),
            Select(StrategyDimension.Access, "find with path compression"),
            Select(StrategyDimension.Algebra, "union of sets"),
            Select(StrategyDimension.Workspace, "parent and size arrays"),
            Select(StrategyDimension.Execution, "Kruskal edge filtering")),
        Configure("QuickFindLabels", "KruskalPartition",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "partition of vertices"),
            Select(StrategyDimension.Storage, "label array"),
            Select(StrategyDimension.Access, "quick-find lookup"),
            Select(StrategyDimension.Algebra, "union of sets"),
            Select(StrategyDimension.Workspace, "label per element"),
            Select(StrategyDimension.Execution, "Kruskal edge filtering")),
        Configure("Reachability", "KruskalPartition",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "partition of vertices"),
            Select(StrategyDimension.Storage, "reachability graph"),
            Select(StrategyDimension.Access, "reachability query"),
            Select(StrategyDimension.Algebra, "union of sets"),
            Select(StrategyDimension.Workspace, "adjacency sets"),
            Select(StrategyDimension.Execution, "Kruskal edge filtering")),
    ];
}
