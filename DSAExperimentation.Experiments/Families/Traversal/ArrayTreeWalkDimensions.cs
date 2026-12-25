using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Traversal;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class ArrayTreeWalkDimensions() : FamilyDimensions(typeof(ArrayTreeWalkConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("ClassNodeWalk",
            Rung.FullySpecialized,
            "Walks a linked-node tree through its child fields.",
            Bound(StrategyDimension.Topology, "the walk assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "each node exposes two named slots", "two slots"),
            Bound(StrategyDimension.Storage, "the tree is linked nodes", "linked nodes"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given tree"),
            Bound(StrategyDimension.Access, "children are the node's fields", "node fields"),
            Bound(StrategyDimension.Algebra, "the walk counts visited nodes", "count walk"),
            Bound(StrategyDimension.Execution, "recursive tree walk", "recursive walk")),
        Template("ArrayIndexWalk",
            Rung.Closed,
            "Walks the same tree through an array-indexed witness.",
            Bound(StrategyDimension.Topology, "the walk assumes a tree supplied by the caller", "tree"),
            Bound(StrategyDimension.Arity, "each node exposes two named slots", "two slots"),
            Bound(StrategyDimension.Storage, "the tree is stored in arrays indexed by node", "indexed array"),
            NotApplicable(StrategyDimension.Balance, "the walk never restructures the given tree"),
            Bound(StrategyDimension.Access, "children are array indices", "array indices"),
            Bound(StrategyDimension.Algebra, "the walk counts visited nodes", "count walk"),
            Bound(StrategyDimension.Execution, "recursive tree walk", "recursive walk")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("ClassNodes", "ClassNodeWalk",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.Storage, "linked nodes"),
            Select(StrategyDimension.Access, "node fields"),
            Select(StrategyDimension.Algebra, "count walk"),
            Select(StrategyDimension.Execution, "recursive walk")),
        Configure("ArrayIndices", "ArrayIndexWalk",
            Select(StrategyDimension.Topology, "tree"),
            Select(StrategyDimension.Arity, "two slots"),
            Select(StrategyDimension.Storage, "indexed array"),
            Select(StrategyDimension.Access, "array indices"),
            Select(StrategyDimension.Algebra, "count walk"),
            Select(StrategyDimension.Execution, "recursive walk")),
    ];
}
