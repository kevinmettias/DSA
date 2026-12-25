using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.BinaryTreeRightSideView;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are BinaryTreeRightSideViewSolution's, the same methods
// BinaryTreeRightSideViewSolutionTests proves correct. A balanced tree keeps every level
// populated, so the buffered-level BFS does real width-proportional work at every
// depth instead of degenerating to a single-node-per-level walk, while the
// right-first DFS follows one root-to-leaf path down and backfills the levels it
// skips.
public class BinaryTreeRightSideViewBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    // LC 199's tree holds at most 100 nodes valued in [-100, 100]; Balanced's values are the node
    // indices 0..NodeCount-1, so both stay inside it.
    [Params(15, 100)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [Benchmark]
    public List<int> LevelGroupedTraversal() =>
        BinaryTreeRightSideViewSolution.RightSideViewByLevelGroupedTraversal(_root);

    [Benchmark(Baseline = true)]
    public List<int> DepthFirstRightFirst() =>
        BinaryTreeRightSideViewSolution.RightSideViewByDepthFirstRightFirst(_root);
}
