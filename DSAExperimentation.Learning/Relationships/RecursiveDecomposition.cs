using DSAExperimentation.LeetCode.Solutions.BalancedBinaryTree;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;
using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MaximumDepthOfBinaryTree;
using DSAExperimentation.LeetCode.Solutions.MinimumDepthOfBinaryTree;
using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The folds slice (ARCHITECTURE 21.4, P1.3): the four tiers, each refining the one above it by the
// guarantee its topology states, and the five tree problems whose strategies reduce to the tier they
// are written at - a hand-written BinaryTreeNode recursion to the binary-tree fold, a call into
// TreeFold or TreeMetrics to the tree fold - with the variation each takes.
internal static class RecursiveDecompositionRelationships
{
    private const string DagGuaranteeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/IDagTopology.cs";

    private const string TreeGuaranteeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/ITreeTopology.cs";

    private const string BinaryTreeSource =
        "DSAExperimentation/Relations/Graphs/Acyclic/Forests/Trees/Binary/BinaryTreeTopology.cs";

    private const string MaxDepthSource =
        "DSAExperimentation.LeetCode.Solutions/MaximumDepthOfBinaryTree/MaximumDepthOfBinaryTreeSolution.cs";

    private const string BalancedSource =
        "DSAExperimentation.LeetCode.Solutions/BalancedBinaryTree/BalancedBinaryTreeSolution.cs";

    private const string MinDepthSource =
        "DSAExperimentation.LeetCode.Solutions/MinimumDepthOfBinaryTree/MinimumDepthOfBinaryTreeSolution.cs";

    private const string MaxPathSumSource =
        "DSAExperimentation.LeetCode.Solutions/BinaryTreeMaximumPathSum/BinaryTreeMaximumPathSumSolution.cs";

    private const string DiameterSource =
        "DSAExperimentation.LeetCode.Solutions/DiameterOfBinaryTree/DiameterOfBinaryTreeSolution.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.Refines(typeof(DagFold), typeof(GraphFold), DagGuaranteeSource),
        Relationship.Refines(typeof(TreeFold), typeof(DagFold), TreeGuaranteeSource),
        Relationship.Refines(typeof(BinaryTreeFold), typeof(TreeFold), BinaryTreeSource),
        Relationship.ReducesTo(
            (typeof(MaximumDepthOfBinaryTreeSolution),
                nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByRecursion)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.HeightMeasure,
            MaxDepthSource),
        Relationship.ReducesTo(
            (typeof(MaximumDepthOfBinaryTreeSolution),
                nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByTreeMetrics)),
            typeof(TreeFold),
            TreeFold.HeightMeasure,
            MaxDepthSource),
        Relationship.ReducesTo(
            (typeof(MaximumDepthOfBinaryTreeSolution), nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByPathSum)),
            typeof(TreeFold),
            TreeFold.HeightMeasure,
            MaxDepthSource),
        Relationship.ReducesTo(
            (typeof(MaximumDepthOfBinaryTreeSolution), nameof(MaximumDepthOfBinaryTreeSolution.MaxDepthByWrittenOutPathSum)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.HeightMeasure,
            MaxDepthSource),
        Relationship.ReducesTo(
            (typeof(BalancedBinaryTreeSolution), nameof(BalancedBinaryTreeSolution.IsBalancedByTopDownHeightCheck)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BalancedVerdict,
            BalancedSource),
        Relationship.ReducesTo(
            (typeof(BalancedBinaryTreeSolution), nameof(BalancedBinaryTreeSolution.IsBalancedByHeightRecursion)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BalancedVerdict,
            BalancedSource),
        Relationship.ReducesTo(
            (typeof(BalancedBinaryTreeSolution), nameof(BalancedBinaryTreeSolution.IsBalancedByGreatestDifference)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BalancedVerdict,
            BalancedSource),
        Relationship.ReducesTo(
            (typeof(MinimumDepthOfBinaryTreeSolution),
                nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByBreadthFirstReduce)),
            typeof(TreeFold),
            TreeFold.LevelOrderFirstLeaf,
            MinDepthSource),
        Relationship.ReducesTo(
            (typeof(MinimumDepthOfBinaryTreeSolution), nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByRecursion)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.ShortestLeaf,
            MinDepthSource),
        Relationship.ReducesTo(
            (typeof(MinimumDepthOfBinaryTreeSolution), nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByPathSum)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.ShortestLeaf,
            MinDepthSource),
        Relationship.ReducesTo(
            (typeof(MinimumDepthOfBinaryTreeSolution), nameof(MinimumDepthOfBinaryTreeSolution.MinDepthByWrittenOutPathSum)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.ShortestLeaf,
            MinDepthSource),
        Relationship.ReducesTo(
            (typeof(BinaryTreeMaximumPathSumSolution),
                nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByGainRecursion)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BentPathExtremum,
            MaxPathSumSource),
        Relationship.ReducesTo(
            (typeof(BinaryTreeMaximumPathSumSolution),
                nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByProductFold)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BentPathExtremum,
            MaxPathSumSource),
        Relationship.ReducesTo(
            (typeof(BinaryTreeMaximumPathSumSolution), nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByPathsKeptAside)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BentPathExtremum,
            MaxPathSumSource),
        Relationship.ReducesTo(
            (typeof(BinaryTreeMaximumPathSumSolution), nameof(BinaryTreeMaximumPathSumSolution.MaxPathSumByWrittenOutPathSum)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.BentPathExtremum,
            MaxPathSumSource),
        Relationship.ReducesTo(
            (typeof(DiameterOfBinaryTreeSolution),
                nameof(DiameterOfBinaryTreeSolution.DiameterByRecomputedHeightPerNode)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.DiameterMeasure,
            DiameterSource),
        Relationship.ReducesTo(
            (typeof(DiameterOfBinaryTreeSolution), nameof(DiameterOfBinaryTreeSolution.DiameterByTreeMetricsFold)),
            typeof(TreeFold),
            TreeFold.DiameterMeasure,
            DiameterSource),
        Relationship.ReducesTo(
            (typeof(DiameterOfBinaryTreeSolution), nameof(DiameterOfBinaryTreeSolution.DiameterByPathSum)),
            typeof(TreeFold),
            TreeFold.DiameterMeasure,
            DiameterSource),
        Relationship.ReducesTo(
            (typeof(DiameterOfBinaryTreeSolution), nameof(DiameterOfBinaryTreeSolution.DiameterByHeightsKeptAside)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.DiameterMeasure,
            DiameterSource),
        Relationship.ReducesTo(
            (typeof(DiameterOfBinaryTreeSolution), nameof(DiameterOfBinaryTreeSolution.DiameterByWrittenOutPathSum)),
            typeof(BinaryTreeFold),
            BinaryTreeFold.DiameterMeasure,
            DiameterSource),
    ];
}
