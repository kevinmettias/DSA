using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Ancestry;

/// <summary>What each implementation of the family fixes, what it leaves open, and what each configuration chooses.</summary>
internal sealed class LowestCommonAncestorDimensions() : FamilyDimensions(typeof(LowestCommonAncestorConfigurations))
{
    /// <inheritdoc/>
    public override IReadOnlyList<ImplementationTemplate> Templates =>
    [
        Template("LowestCommonAncestor",
            Rung.Closed,
            "A lowest-common-ancestor oracle over a pre-order tour held in a range-minimum structure or climbed directly.",
            Bound(StrategyDimension.Identity, "tour positions", "tour positions"),
            Bound(StrategyDimension.Topology, "a rooted tree", "rooted tree"),
            Open(StrategyDimension.Storage, "the ancestor structure", "sparse table", "bottom-up segment tree", "recursive segment tree", "hard-wired segment tree", "jump pointers", "parent links"),
            NotApplicable(StrategyDimension.Balance, "the tree is given and never balanced"),
            Bound(StrategyDimension.Access, "a tour range minimum or ancestor climb", "pre-order tour range minimum or ancestor climb"),
            Bound(StrategyDimension.Algebra, "minimum depth over the pre-order tour", "minimum depth over the pre-order tour"),
            Open(StrategyDimension.Workspace, "the derived ancestor workspace", "tour positions and sparse table", "position array and segment tree", "hard-wired position tree", "jump table", "parent links only"),
            Open(StrategyDimension.Execution, "the ancestor query procedure", "sparse table RMQ", "segment tree RMQ", "hard-wired segment tree climb", "power-of-two jumping", "parent climbing")),
    ];

    /// <inheritdoc/>
    public override IReadOnlyList<ConfigurationDimensions> Configurations =>
    [
        Configure("TourOverSparseTable", "LowestCommonAncestor",
            Select(StrategyDimension.Identity, "tour positions"),
            Select(StrategyDimension.Topology, "rooted tree"),
            Select(StrategyDimension.Storage, "sparse table"),
            Select(StrategyDimension.Access, "pre-order tour range minimum or ancestor climb"),
            Select(StrategyDimension.Algebra, "minimum depth over the pre-order tour"),
            Select(StrategyDimension.Workspace, "tour positions and sparse table"),
            Select(StrategyDimension.Execution, "sparse table RMQ")),
        Configure("TourOverBottomUpSegmentTree", "LowestCommonAncestor",
            Select(StrategyDimension.Identity, "tour positions"),
            Select(StrategyDimension.Topology, "rooted tree"),
            Select(StrategyDimension.Storage, "bottom-up segment tree"),
            Select(StrategyDimension.Access, "pre-order tour range minimum or ancestor climb"),
            Select(StrategyDimension.Algebra, "minimum depth over the pre-order tour"),
            Select(StrategyDimension.Workspace, "position array and segment tree"),
            Select(StrategyDimension.Execution, "segment tree RMQ")),
        Configure("TourOverRecursiveSegmentTree", "LowestCommonAncestor",
            Select(StrategyDimension.Identity, "tour positions"),
            Select(StrategyDimension.Topology, "rooted tree"),
            Select(StrategyDimension.Storage, "recursive segment tree"),
            Select(StrategyDimension.Access, "pre-order tour range minimum or ancestor climb"),
            Select(StrategyDimension.Algebra, "minimum depth over the pre-order tour"),
            Select(StrategyDimension.Workspace, "position array and segment tree"),
            Select(StrategyDimension.Execution, "segment tree RMQ")),
        Configure("PreOrderSegmentTree", "LowestCommonAncestor",
            Select(StrategyDimension.Identity, "tour positions"),
            Select(StrategyDimension.Topology, "rooted tree"),
            Select(StrategyDimension.Storage, "hard-wired segment tree"),
            Select(StrategyDimension.Access, "pre-order tour range minimum or ancestor climb"),
            Select(StrategyDimension.Algebra, "minimum depth over the pre-order tour"),
            Select(StrategyDimension.Workspace, "hard-wired position tree"),
            Select(StrategyDimension.Execution, "hard-wired segment tree climb")),
        Configure("JumpPointers", "LowestCommonAncestor",
            Select(StrategyDimension.Identity, "tour positions"),
            Select(StrategyDimension.Topology, "rooted tree"),
            Select(StrategyDimension.Storage, "jump pointers"),
            Select(StrategyDimension.Access, "pre-order tour range minimum or ancestor climb"),
            Select(StrategyDimension.Algebra, "minimum depth over the pre-order tour"),
            Select(StrategyDimension.Workspace, "jump table"),
            Select(StrategyDimension.Execution, "power-of-two jumping")),
        Configure("Climbing", "LowestCommonAncestor",
            Select(StrategyDimension.Identity, "tour positions"),
            Select(StrategyDimension.Topology, "rooted tree"),
            Select(StrategyDimension.Storage, "parent links"),
            Select(StrategyDimension.Access, "pre-order tour range minimum or ancestor climb"),
            Select(StrategyDimension.Algebra, "minimum depth over the pre-order tour"),
            Select(StrategyDimension.Workspace, "parent links only"),
            Select(StrategyDimension.Execution, "parent climbing")),
    ];
}
