using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.ConvertBSTToGreaterTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Convert BST to Greater Tree (LC 538): the walk from the largest key down, written by hand, vs. the library's in-order
// walk with its slots mirrored and a hook that adds up. Both make one walk and keep one sum, so what is compared is the
// cost of the composition. Each [Benchmark] clones the shared tree first (the RotateImage
// convention for a mutate-in-place problem) so repeated BenchmarkDotNet invocations
// each start from the same untransformed values instead of re-transforming an
// already-transformed tree, and returns the transformed clone's root.
public class ConvertBSTToGreaterTreeBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    // LC 538's tree holds at most 10^4 nodes and is promised to be a BST, so it is
    // CompleteSearchTrees' in-order-ranked complete tree rather than Balanced's heap.
    [Params(500, 10_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = CompleteSearchTrees.InOrderRanked(NodeCount);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public BinaryTreeNode<int>? ManualReverseInOrder() => ConvertBSTToGreaterTreeSolution.ConvertByReverseInOrder(BinaryTrees.Clone(_root));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public BinaryTreeNode<int>? InOrderTraversalHooks() => ConvertBSTToGreaterTreeSolution.ConvertByInOrderHooks(BinaryTrees.Clone(_root));
}
