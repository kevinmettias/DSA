using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Metrics;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

internal static class TreeFoldBenchmarkFixtures
{
    public static int Fold<TStrategy>(BinaryTreeNode<int> root)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>>
        => TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            TStrategy, SizeAlgebra<BinaryTreeNode<int>>, int>(root);
}
