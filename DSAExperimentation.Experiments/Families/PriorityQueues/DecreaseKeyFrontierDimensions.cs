using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.PriorityQueues;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class DecreaseKeyFrontierDimensions() : FamilyDimensions(typeof(DecreaseKeyFrontierConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("DecreaseKeyFrontier",
            Rung.Closed,
            "Dijkstra over a weighted graph with the decrease-key frontier chosen by storage and heap arity.",
            Bound(StrategyDimension.Identity, "integer vertices", "integer vertices"),
            Bound(StrategyDimension.Topology, "a weighted graph", "weighted graph"),
            Open(StrategyDimension.Arity, "the heap shape or no tree shape", "binary shape", "4-ary shape", "16-ary shape", "no tree shape"),
            Open(StrategyDimension.Storage, "the frontier storage", "indexed binary heap", "indexed tree heap over binary shape", "indexed tree heap over 4-ary shape", "indexed tree heap over 16-ary shape", "scanned queue"),
            NotApplicable(StrategyDimension.Balance, "the frontier shape is fixed and never balanced"),
            Bound(StrategyDimension.Access, "frontier insert and decrease key", "frontier insert and decrease key"),
            Bound(StrategyDimension.Algebra, "Dijkstra relaxation", "Dijkstra relaxation"),
            Open(StrategyDimension.Workspace, "the frontier index and storage", "heap and position index", "heap array and positions", "frontier scan"),
            Open(StrategyDimension.Execution, "the decrease-key Dijkstra execution", "decrease-key Dijkstra over binary heap", "decrease-key Dijkstra over tree heap", "decrease-key Dijkstra over 4-ary heap", "decrease-key Dijkstra over 16-ary heap", "decrease-key Dijkstra over scan frontier")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("BinaryIndexedHeap", "DecreaseKeyFrontier",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Arity, "binary shape"),
            Select(StrategyDimension.Storage, "indexed binary heap"),
            Select(StrategyDimension.Access, "frontier insert and decrease key"),
            Select(StrategyDimension.Algebra, "Dijkstra relaxation"),
            Select(StrategyDimension.Workspace, "heap and position index"),
            Select(StrategyDimension.Execution, "decrease-key Dijkstra over binary heap")),
        Configure("TreeHeapBinary", "DecreaseKeyFrontier",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Arity, "binary shape"),
            Select(StrategyDimension.Storage, "indexed tree heap over binary shape"),
            Select(StrategyDimension.Access, "frontier insert and decrease key"),
            Select(StrategyDimension.Algebra, "Dijkstra relaxation"),
            Select(StrategyDimension.Workspace, "heap array and positions"),
            Select(StrategyDimension.Execution, "decrease-key Dijkstra over tree heap")),
        Configure("TreeHeapFourAry", "DecreaseKeyFrontier",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Arity, "4-ary shape"),
            Select(StrategyDimension.Storage, "indexed tree heap over 4-ary shape"),
            Select(StrategyDimension.Access, "frontier insert and decrease key"),
            Select(StrategyDimension.Algebra, "Dijkstra relaxation"),
            Select(StrategyDimension.Workspace, "heap array and positions"),
            Select(StrategyDimension.Execution, "decrease-key Dijkstra over 4-ary heap")),
        Configure("TreeHeapSixteenAry", "DecreaseKeyFrontier",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Arity, "16-ary shape"),
            Select(StrategyDimension.Storage, "indexed tree heap over 16-ary shape"),
            Select(StrategyDimension.Access, "frontier insert and decrease key"),
            Select(StrategyDimension.Algebra, "Dijkstra relaxation"),
            Select(StrategyDimension.Workspace, "heap array and positions"),
            Select(StrategyDimension.Execution, "decrease-key Dijkstra over 16-ary heap")),
        Configure("Scan", "DecreaseKeyFrontier",
            Select(StrategyDimension.Identity, "integer vertices"),
            Select(StrategyDimension.Topology, "weighted graph"),
            Select(StrategyDimension.Arity, "no tree shape"),
            Select(StrategyDimension.Storage, "scanned queue"),
            Select(StrategyDimension.Access, "frontier insert and decrease key"),
            Select(StrategyDimension.Algebra, "Dijkstra relaxation"),
            Select(StrategyDimension.Workspace, "frontier scan"),
            Select(StrategyDimension.Execution, "decrease-key Dijkstra over scan frontier")),
    ];
}
