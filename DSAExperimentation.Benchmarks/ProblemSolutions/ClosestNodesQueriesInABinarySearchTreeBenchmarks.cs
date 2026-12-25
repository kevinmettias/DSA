using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.ClosestNodesQueriesInABinarySearchTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are ClosestNodesQueriesInABinarySearchTreeSolution's, the
// same methods ClosestNodesQueriesInABinarySearchTreeSolutionTests proves correct.
// LinearScanPerQuery rescans every node for every query and ignores the BST
// invariant entirely - O(n * queries) - while InOrderBinarySearch spends one
// in-order walk on an ascending buffer and then bisects it per query, O(n + queries
// * log n). The tree is built in [GlobalSetup] with this repo's own
// BinarySearchTree<int>.Insert over a shuffled distinct-value permutation, the same
// random-insertion-order precedent AllElementsInTwoBinarySearchTreesBenchmarks uses,
// so height stays close to O(log n) rather than degenerating on ascending input.
public class ClosestNodesQueriesInABinarySearchTreeBenchmarks
{
    private const int RandomSeed = 2476; // LeetCode problem number

    private const int MaxQueryOffset = 5;

    // LC 2476's node values and queries both start at 1, so the tree's values sit this far above
    // zero and the queries, which reach MaxQueryOffset past either end of them, never go below 1.
    private const int ValueShift = MaxQueryOffset + 1;

    private BinaryTreeNode<int>? _root;

    private int[] _queries = [];
    [Params(500, 20_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        // One Random drives both the shuffle and the query draws below, exactly as the
        // inline version did, so the query stream stays the one every measurement of
        // this harness was recorded against.
        var random = new Random(RandomSeed);
        var values = SeededSequences.ShuffledZeroTo(NodeCount, random);

        var tree = new BinarySearchTree<int>();

        foreach (var value in values)
        {
            tree.Insert(value + ValueShift);
        }

        _root = tree.Root;
        _queries = SeededDraws.Values(
            NodeCount, ValueShift - MaxQueryOffset, NodeCount + ValueShift + MaxQueryOffset, random);
    }

    [Benchmark(Baseline = true)]
    public int[][] LinearScanPerQuery() =>
        ClosestNodesQueriesInABinarySearchTreeSolution.ClosestNodesByLinearScan(_root, _queries);

    [Benchmark]
    public int[][] InOrderBinarySearch() =>
        ClosestNodesQueriesInABinarySearchTreeSolution.ClosestNodesByInOrderBinarySearch(_root, _queries);
}
