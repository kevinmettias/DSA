using DSAExperimentation.Experiments.Families.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One fold, one algebra, one tree, three topology tiers. A binary tree satisfies every tier's
// bound (ITreeTopology refines IDagTopology refines IGraphTopology), so each entry point can be
// handed the same input and must give the same answer; what differs is only the defence each tier
// pays for - none for TreeFold, a memo for DagFold, a memo plus an in-progress set for CheckedFold.
// The tier functions live with the configurations in FoldTierConfigurations (phase 5); these helpers keep the harness
// tests' entry points.
internal static class FoldTierBenchmarkFixtures
{
    public static int TreeTier(BinaryTreeNode<int> root) =>
        FoldTierConfigurations.TreeTierStrategy.Evaluate(default, root);

    public static int DagTier(BinaryTreeNode<int> root) =>
        FoldTierConfigurations.DagTierStrategy.Evaluate(default, root);

    // A tree has no cycle for CheckedFold to report, so its success flag is always true here and
    // the size is the whole answer.
    public static int GraphTier(BinaryTreeNode<int> root) =>
        FoldTierConfigurations.GraphTierStrategy.Evaluate(default, root);
}
