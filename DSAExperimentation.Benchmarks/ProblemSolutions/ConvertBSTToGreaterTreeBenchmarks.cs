using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.ConvertBSTToGreaterTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Convert BST to Greater Tree (LC 538): a hand-rolled recursive reverse in-order walk
// (right, visit+accumulate, left) - the textbook single-pass solution - vs. this
// repo's own ascending-only InOrderTraversal/IInOrderHooks, composed into the same
// result via two ascending passes (collect values, then reassign a precomputed
// suffix sum) since InOrderTraversal is hardwired left-then-right with no reverse
// option (see its own doc comment). Not an asymptotic win for the composed version -
// both are O(n) time - the comparison instead surfaces the real cost of that missing
// traversal direction: a second array allocation and a second full walk, the same
// "genuinely-distinct walk mechanics" shape KthSmallestElementInABSTBenchmarks
// already uses. Each [Benchmark] clones the shared tree first (the RotateImage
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
