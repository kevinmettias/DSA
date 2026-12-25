using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.SmallestSubtreeWithAllTheDeepestNodes;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are SmallestSubtreeWithAllTheDeepestNodesSolution's, the
// same methods SmallestSubtreeWithAllTheDeepestNodesSolutionTests proves correct - a
// hand-rolled (depth, node) recursion vs. this repo's own TreeFold engine closed
// over DeepestSubtreeAlgebra. The tree is built complete (heap-shaped) so recursion
// depth stays O(log n) at both sizes, and NodeCount stops at LC 865's 500 nodes, whose
// values 0..499 stay inside its unique [0, 500].
//
// Each arm returns the answer node itself.
public class SmallestSubtreeWithAllTheDeepestNodesBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(50, 500)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [Benchmark(Baseline = true)]
    public BinaryTreeNode<int>? HandRolledRecursion() =>
        SmallestSubtreeWithAllTheDeepestNodesSolution.SubtreeWithAllDeepestByRecursion(_root);

    [Benchmark]
    public BinaryTreeNode<int>? TreeFoldWithAlgebra() =>
        SmallestSubtreeWithAllTheDeepestNodesSolution.SubtreeWithAllDeepestByTreeFold(_root);
}
