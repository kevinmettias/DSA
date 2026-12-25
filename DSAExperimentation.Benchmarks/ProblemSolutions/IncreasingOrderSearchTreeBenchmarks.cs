using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.IncreasingOrderSearchTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are IncreasingOrderSearchTreeSolution's, the same methods
// IncreasingOrderSearchTreeSolutionTests proves correct. A hand-rolled recursive in-order walk
// (no repo primitive) threading a running tail node through recursive parameters and
// return values, vs. this repo's own InOrderTraversal/IInOrderHooks doing the identical
// Left=null/Right=tail relink through a hook that carries the tail - the same
// genuinely-distinct-walk-mechanics comparison KthSmallestElementInABSTBenchmarks
// already makes for LC 230, not an asymptotic win (both are O(n)). [GlobalSetup]
// inserts the shuffled source values into this repo's own BinarySearchTree<int> once,
// and each [Benchmark] clones that tree, because both walks mutate the tree's Left/Right
// pointers in place and would otherwise corrupt a later iteration - the same
// per-invocation restore ConvertBSTToGreaterTreeBenchmarks does with BinaryTrees.Clone. The
// clone is timed on purpose, so every arm pays the same O(n) copy rather than the
// O(n log n) of re-inserting every value. Each arm returns the relinked chain's root.
// NodeCount stops at LC 897's 100-node cap.
public class IncreasingOrderSearchTreeBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(10, 100)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var tree = new BinarySearchTree<int>();

        foreach (var value in SeededSequences.ShuffledOneTo(NodeCount, seed: 1))
        {
            tree.Insert(value);
        }

        _root = tree.Root!;
    }

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public BinaryTreeNode<int>? RecursiveRelink() =>
        IncreasingOrderSearchTreeSolution.IncreasingBstByRecursiveRelink(BinaryTrees.Clone(_root));

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public BinaryTreeNode<int>? InOrderTraversalHooks() =>
        IncreasingOrderSearchTreeSolution.IncreasingBstByInOrderHooks(BinaryTrees.Clone(_root));
}
