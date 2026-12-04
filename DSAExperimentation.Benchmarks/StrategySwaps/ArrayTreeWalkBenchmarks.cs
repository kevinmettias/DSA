using DSAExperimentation.Algorithms.Folding;
using DSAExperimentation.Algorithms.Folding.Dags.Trees;
using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Graph.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graph.Dags.Trees;
using DSAExperimentation.DataStructures.Graph.Dags.Trees.Arrays;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The same tree folded through the same engine twice: once over the class nodes ParentArrayTree.Build
// makes and RootedTreeTopology lists their children from, and once over a parent array's own ids
// through the array-and-index witness, whose child table ParentArraySuccessors builds once. The two
// arms answer the same node count by construction, so the row is the cost the array witness adds or
// saves over the class-node representation on a balanced tree. The phase measurement judges it; no
// claim is made here.
public class ArrayTreeWalkBenchmarks
{
    private RootedTreeNode _root = null!;

    private ParentArraySuccessors _successors;

    [Params(1_000, 100_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var parent = BalancedParentArray(NodeCount);

        _root = ParentArrayTree.Build(parent)[0];
        _successors = new ParentArraySuccessors(parent);
    }

    // The complete binary tree in array order: node i's parent is (i - 1) / 2, so the tree is
    // balanced, the deepest a given count admits, and it rebuilds identically from the parameter.
    private static int[] BalancedParentArray(int nodeCount)
    {
        var parent = new int[nodeCount];
        parent[0] = ParentArrayTree.NoParent;

        for (var node = 1; node < nodeCount; node++)
        {
            parent[node] = (node - 1) / AlgorithmConstants.BranchingFactor;
        }

        return parent;
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int ClassNodes() =>
        TreeFold.Fold<
            RootedTreeNode,
            RootedTreeTopology,
            ListChildren<RootedTreeNode>,
            CountNodes<RootedTreeNode>,
            int>(_root);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int ArrayIndices() =>
        TreeFold.Fold<ParentArraySuccessors, int, OffsetChildren, CountNodes<int>, int>(
            _successors, 0, default);

    // check-test-coverage: allow-untested -- the fold algebra is a private helper implementing
    // IFoldAlgebra for the two arms: the harness invokes its arms, and the agreement of their answers
    // is BenchmarkArmsTests' rule, not a test of this helper in its own right.
    private readonly struct CountNodes<TNode> : IFoldAlgebra<TNode, int>
    {
        public int Empty => 0;

        public int Combine(TNode node, ReadOnlySpan<int> children)
        {
            var count = 1;

            foreach (var child in children)
            {
                count += child;
            }

            return count;
        }
    }
}
