using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.RecoverBinarySearchTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are RecoverBinarySearchTreeSolution's, the same methods
// RecoverBinarySearchTreeSolutionTests proves correct. Both strategies mutate the tree they
// are handed - LeetCode's actual recoverTree operation - so [IterationSetup] rebuilds
// a fresh corrupted BST before every iteration rather than reusing the one
// [GlobalSetup] built, which a single successful recovery would leave sorted.
public class RecoverBinarySearchTreeBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(100, 1_000)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup() => _root = RecoverBinarySearchTreeWorkloads.BuildCorruptedBst(Size);

    [IterationSetup]
    public void IterationSetup() => _root = RecoverBinarySearchTreeWorkloads.BuildCorruptedBst(Size);

    [Benchmark(Baseline = true)]
    public void ManualRecursiveScan() => RecoverBinarySearchTreeSolution.RecoverByManualRecursiveScan(_root);

    [Benchmark]
    public void InOrderTraversalHooks() => RecoverBinarySearchTreeSolution.RecoverByInOrderHooks(_root);
}
