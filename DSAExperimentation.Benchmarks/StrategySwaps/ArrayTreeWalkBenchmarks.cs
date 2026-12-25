using DSAExperimentation.DataStructures;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Traversal;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The same tree folded through the same engine twice: once over the class nodes ParentArrayTree.Build
// makes and RootedTreeTopology lists their children from, and once over a parent array's own ids
// through the array-and-index witness, whose child table ParentArraySuccessors builds once. The two
// arms answer the same node count by construction, so the row is the cost the array witness adds or
// saves over the class-node representation on a balanced tree. The phase measurement judges it; no
// claim is made here.
// Its arms are generated from ArrayTreeWalkConfigurations (phase 5): one per configuration declared benchmarked, each Arm
// over the walk strategy, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(ArrayTreeWalkConfigurations))]
public partial class ArrayTreeWalkBenchmarks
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

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TWalk>(TWalk configuration)
        where TWalk : struct, ArrayTreeWalkConfigurations.IArrayTreeWalk<TWalk> =>
        TWalk.Count(configuration, _root, _successors);
}
