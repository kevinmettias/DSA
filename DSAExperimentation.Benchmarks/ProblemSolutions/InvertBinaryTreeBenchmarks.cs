using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.InvertBinaryTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: the single arm is InvertBinaryTreeSolution's, the same method
// InvertBinaryTreeSolutionTests proves correct. The original benchmark's two [Benchmark]
// arms were unimplemented stubs (each just returned the literal 1, ignoring the
// tree entirely), so there was nothing to preserve from them beyond the fact that
// this benchmark exists.
//
// The strategy mutates the tree it is handed, so each invocation clones the
// shared tree first (the FlattenBinaryTreeToLinkedList convention for a
// mutate-in-place problem) rather than re-inverting an already-inverted tree on
// every later call. Returns the inverted clone. It returned void before, which
// dropped the arm's only answer.
//
// NodeCount stops at LC 226's 100-node cap; the tree's values 0..NodeCount-1 stay
// inside its [-100, 100].
public class InvertBinaryTreeBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(10, 100)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public BinaryTreeNode<int>? RecursiveSwap() => InvertBinaryTreeSolution.InvertByRecursiveSwap(BinaryTrees.Clone(_root));
}
