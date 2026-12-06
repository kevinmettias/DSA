using DSAExperimentation.Algorithms.Folding;
using DSAExperimentation.Algorithms.Folding.Dags.Trees;
using DSAExperimentation.Algorithms.Metrics;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

internal static class TreeFoldBenchmarkFixtures
{
    public static int Fold<TStrategy>(BinaryTreeNode<int> root)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>>
        => TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            TStrategy, SizeAlgebra<BinaryTreeNode<int>>, int>(root);
}
