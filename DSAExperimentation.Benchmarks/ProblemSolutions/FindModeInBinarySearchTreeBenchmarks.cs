using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.FindModeInBinarySearchTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are FindModeInBinarySearchTreeSolution's, the same
// methods FindModeInBinarySearchTreeSolutionTests proves correct. LC 501 caps the
// tree at 10^4 nodes, so the larger NodeCount is that cap.
public class FindModeInBinarySearchTreeBenchmarks
{
    // Average node count per distinct value, so the tree has realistic duplicate runs.
    private const int NodesPerDistinctValue = 20;

    // LeetCode problem number for Find Mode in Binary Search Tree.
    private const int RandomSeed = 501;

    private BinaryTreeNode<int>? _root;

    [Params(500, 10_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = FindModeInBinarySearchTreeWorkloads.BuildTree(NodeCount, NodesPerDistinctValue, RandomSeed);

    [Benchmark(Baseline = true)]
    public int[] HashMapFrequencyCount() =>
        FindModeInBinarySearchTreeSolution.FindModeByHashMapFrequencyCount(_root);

    [Benchmark]
    public int[] InOrderTraversalStreak() =>
        FindModeInBinarySearchTreeSolution.FindModeByInOrderTraversalStreak(_root);
}
