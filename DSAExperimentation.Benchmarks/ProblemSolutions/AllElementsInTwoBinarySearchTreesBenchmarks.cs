using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.AllElementsInTwoBinarySearchTrees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are AllElementsInTwoBinarySearchTreesSolution's, the same
// methods AllElementsInTwoBinarySearchTreesSolutionTests proves correct. CollectAllThenSort
// dumps every node from both trees into one list and sorts it - O((n+m) log(n+m)) -
// while InOrderTraversalMerge collects each tree's already-ascending sequence and
// two-pointer merges them in O(n+m). Both trees are built here with this repo's own
// BinarySearchTree<int>.Insert over a shuffled permutation, so insertion order stays
// randomized (no adversarial ascending-order degeneration) the same way
// FindModeInBinarySearchTreeBenchmarks' fixture is shuffled.
public class AllElementsInTwoBinarySearchTreesBenchmarks
{
    private const int RandomSeedTree1 = 1305; // LeetCode problem number
    private const int RandomSeedTree2 = 1306;

    private BinaryTreeNode<int>? _root1;

    private BinaryTreeNode<int>? _root2;
    [Params(300, 5_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _root1 = BuildTree(seed: RandomSeedTree1);
        _root2 = BuildTree(seed: RandomSeedTree2);
    }

    private BinaryTreeNode<int>? BuildTree(int seed)
    {
        var values = SeededSequences.ShuffledZeroTo(NodeCount, seed);

        var tree = new BinarySearchTree<int>();
        foreach (var value in values)
        {
            tree.Insert(value);
        }

        return tree.Root;
    }

    [Benchmark(Baseline = true)]
    public int[] CollectAllThenSort() =>
        AllElementsInTwoBinarySearchTreesSolution.GetAllElementsByCollectThenSort(_root1, _root2);

    [Benchmark]
    public int[] InOrderTraversalMerge() =>
        AllElementsInTwoBinarySearchTreesSolution.GetAllElementsByInOrderMerge(_root1, _root2);
}
