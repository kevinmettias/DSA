using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

internal static class TreeFoldBenchmarkFixtures
{
    public static int Fold<TStrategy>(BinaryTreeNode<int> root)
        where TStrategy : struct, IFoldEvaluationStrategy<BinaryTreeNode<int>>
        => TreeFold.Fold<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            TStrategy, SizeAlgebra<BinaryTreeNode<int>>, int>(root);
}
