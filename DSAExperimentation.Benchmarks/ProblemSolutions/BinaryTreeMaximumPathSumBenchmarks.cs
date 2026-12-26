using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeMaximumPathSum;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: the arms are BinaryTreeMaximumPathSumSolution's, the same
// methods BinaryTreeMaximumPathSumSolutionTests proves correct: the interview
// gain recursion with its `ref best` accumulator, the pure product fold over TreeFold
// in both its forms, and the fold with the best kept beside it. The tree is complete - LeetCode's level-order array with no gaps -
// with values drawn from a seeded Random across LC 124's whole [-1000, 1000], so
// a subtree's gain is often negative and dropped, and the answer is decided at
// nodes throughout the tree rather than only by the root's return value.
// NodeCount stops at LC 124's 30,000-node cap.
public class BinaryTreeMaximumPathSumBenchmarks
{
    private const int RandomSeed = 124; // LC problem number
    private const int MinValue = -1_000;
    private const int MaxValue = 1_000;

    private BinaryTreeNode<int>? _root;

    [Params(300, 3_000, 30_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var levelOrder = SeededDraws.Values(NodeCount, MinValue, MaxValue + 1, new Random(RandomSeed));
        _root = BinaryTrees.Complete(levelOrder);
    }

    [Benchmark(Baseline = true)]
    public int GainRecursion() => BinaryTreeMaximumPathSumSolution.MaxPathSumByGainRecursion(_root);

    [Benchmark]
    public int ProductFold() => BinaryTreeMaximumPathSumSolution.MaxPathSumByProductFold(_root);

    [Benchmark]
    public int WrittenOutPathSum() => BinaryTreeMaximumPathSumSolution.MaxPathSumByWrittenOutPathSum(_root);

    [Benchmark]
    public int PathsKeptAside() => BinaryTreeMaximumPathSumSolution.MaxPathSumByPathsKeptAside(_root);
}
