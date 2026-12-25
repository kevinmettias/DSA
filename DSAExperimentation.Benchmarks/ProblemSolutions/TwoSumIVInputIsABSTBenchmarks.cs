using DSAExperimentation.LeetCode.Solutions.TwoSumIVInputIsABST;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are TwoSumIVInputIsABSTSolution's, the same methods
// TwoSumIVInputIsABSTSolutionTests proves correct. Target is deliberately unreachable
// (every node value non-negative, target negative), so the answer is false and both
// strategies are forced through their full worst-case walk
// instead of an early exit on the first invocation making the nested-loop
// baseline look artificially competitive.
public class TwoSumIVInputIsABSTBenchmarks
{
    private const int Target = -1;
    private const int RandomSeed = 653;

    private BinarySearchTree<int> _tree = new();

    [Params(200, 5_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        var values = Enumerable.Range(0, NodeCount).ToArray();

        for (var i = values.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (values[i], values[j]) = (values[j], values[i]);
        }

        _tree = new BinarySearchTree<int>();

        foreach (var value in values)
        {
            _tree.Insert(value);
        }
    }

    [Benchmark(Baseline = true)]
    public bool HasTargetPairByNestedPairScan() =>
        TwoSumIVInputIsABSTSolution.HasTargetPairByNestedPairScan(_tree.Root, Target);

    [Benchmark]
    public bool HasTargetPairByDepthFirstSetLookup() =>
        TwoSumIVInputIsABSTSolution.HasTargetPairByDepthFirstSetLookup(_tree.Root, Target);
}
