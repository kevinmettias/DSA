using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.HouseRobberIII;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are HouseRobberIIISolution's, the same methods
// HouseRobberIIISolutionTests proves correct - a hand-rolled post-order recursion vs. this
// repo's generic TreeFold engine closed over RobFoldAlgebra, over a random full
// binary tree of the given depth. Depth 12 (8,191 nodes) is the deepest full tree
// inside LC 337's 10^4-node bound.
public class HouseRobberIIIBenchmarks
{
    private const int Seed = 1;

    private BinaryTreeNode<int> _root = null!;

    [Params(10, 12)]
    public int Depth { get; set; }

    [GlobalSetup]
    public void Setup() => _root = HouseRobberIIIWorkloads.RandomFullTree(Depth, Seed);

    [Benchmark(Baseline = true)]
    public int RecursivePair() => HouseRobberIIISolution.RobByRecursivePair(_root);

    [Benchmark]
    public int TreeFoldAlgebra() => HouseRobberIIISolution.RobByTreeFoldAlgebra(_root);
}
