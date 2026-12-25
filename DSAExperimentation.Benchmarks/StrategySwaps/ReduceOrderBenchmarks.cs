using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Traversal;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Compares this repo's own IReduceOrderStrategy implementations (BreadthFirst vs
// DepthFirst) on a balanced tree with DistanceMapReduceAlgebra - a tree's unique
// ancestry makes each node's depth structurally fixed regardless of visit order,
// so (unlike most IReduceAlgebra choices, per that interface's own doc comment)
// this specific algebra is order-insensitive: same result either way, so the
// comparison is purely about traversal mechanics (explicit queue vs recursion).
// Its arms are generated from ReduceOrderConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the order strategy, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(ReduceOrderConfigurations))]
public partial class ReduceOrderBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(10_000, 200_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TOrderStrategy>(TOrderStrategy configuration)
        where TOrderStrategy : struct, IReduceOrderStrategy<BinaryTreeNode<int>> =>
        RunReduce(configuration);

    private int RunReduce<TOrderStrategy>(TOrderStrategy _)
        where TOrderStrategy : struct, IReduceOrderStrategy<BinaryTreeNode<int>>
        => Reduce.Tree<
            BinaryTreeNode<int>, BinaryTreeTopology<int>, BinaryTreeChildren<int>,
            TOrderStrategy, DistanceMapReduceAlgebra<BinaryTreeNode<int>>, Dictionary<BinaryTreeNode<int>, int>>(
            _root).Count;
}
