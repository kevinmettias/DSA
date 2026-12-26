using DSAExperimentation.LeetCode.Solutions.DiameterOfBinaryTree;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Diameter of Binary Tree (LC 543): a naive recursive height-per-node approach,
// O(n^2) overall, vs. this repo's own TreeMetrics.Diameter fold, O(n). See
// DiameterOfBinaryTreeSolution for what each strategy does.
public class DiameterOfBinaryTreeBenchmarks
{
    // How many values the nodes cycle through: 0..100.
    private const int NodeValueCount = 101;

    private BinaryTreeNode<int> _root = null!;

    [Params(200, 2_000)]
    public int NodeCount { get; set; }

    // A left-skewed chain, not a bushy random tree: the naive baseline's O(n^2)
    // comes from recomputing a full-height walk at every node, and that only
    // shows up for real on an unbalanced tree - a random-parent tree stays
    // O(log n) deep, which lets the naive approach's real cost degrade to
    // O(n log n) and hide the split TreeMetrics.Diameter's genuine O(n) is
    // actually being compared against. Node values cycle through 0..100, inside
    // LC 543's -100..100; the diameter never reads them.
    [GlobalSetup]
    public void Setup()
    {
        _root = new BinaryTreeNode<int>(0);
        var current = _root;

        for (var i = 1; i < NodeCount; i++)
        {
            current.Left = new BinaryTreeNode<int>(i % NodeValueCount);
            current = current.Left;
        }
    }

    [Benchmark(Baseline = true)]
    public int RecomputedHeightPerNode() => DiameterOfBinaryTreeSolution.DiameterByRecomputedHeightPerNode(_root);

    [Benchmark]
    public int TreeMetricsDiameter() => DiameterOfBinaryTreeSolution.DiameterByTreeMetricsFold(_root);

    [Benchmark]
    public int PathSum() => DiameterOfBinaryTreeSolution.DiameterByPathSum(_root);

    [Benchmark]
    public int WrittenOutPathSum() => DiameterOfBinaryTreeSolution.DiameterByWrittenOutPathSum(_root);

    [Benchmark]
    public int HeightsKeptAside() => DiameterOfBinaryTreeSolution.DiameterByHeightsKeptAside(_root);
}
