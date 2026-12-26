using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.MaximumSumBSTInBinaryTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: the arms are MaximumSumBSTInBinaryTreeSolution's, the same methods
// MaximumSumBSTInBinaryTreeSolutionTests proves correct. The baseline revalidates and re-sums
// each node's whole subtree independently (O(n) work at every one of n nodes, so
// O(n^2)) against the single bottom-up pass (O(n)). Fixtures.BinaryTrees.Skewed's
// strictly increasing right-only chain is itself a valid BST end to end, the same
// reason DiameterOfBinaryTreeBenchmarks reuses a skewed shape - it keeps the naive
// baseline's cost real instead of hidden behind O(log n) depth.
public class MaximumSumBSTInBinaryTreeBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(200, 2_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Skewed(NodeCount);

    [Benchmark(Baseline = true)]
    public int RevalidatePerNode() =>
        MaximumSumBSTInBinaryTreeSolution.MaxSumBSTByRevalidatingEachNode(_root);

    [Benchmark]
    public int OnePassBottomUpScan() =>
        MaximumSumBSTInBinaryTreeSolution.MaxSumBSTByBottomUpScan(_root);

    [Benchmark]
    public int GatheredSums() =>
        MaximumSumBSTInBinaryTreeSolution.MaxSumBSTByGatheredSums(_root);
}
