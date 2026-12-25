using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Traversal;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One reduce over one balanced tree, entered once through each topology tier: Reduce.Tree wires in
// the unguarded visit a tree's unique ancestry allows, Reduce.Graph the tracked visit an arbitrary
// graph needs. Same order, same algebra, same answer, so the ratio is the cost of the graph tier's
// visited-set guard and nothing else.
// Its arms are generated from VisitGuardConfigurations (phase 5): one per configuration declared benchmarked, each Arm
// over the tier strategy, the declared baseline marked so; this class keeps the tree.
[ArmConfigurations(typeof(VisitGuardConfigurations))]
public partial class VisitGuardBenchmarks
{
    private BinaryTreeNode<int> _root = null!;

    [Params(10_000, 200_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _root = BinaryTrees.Balanced(NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int Arm<TTier>(TTier configuration)
        where TTier : struct, VisitGuardConfigurations.IVisitGuardTier<TTier> =>
        TTier.Count(configuration, _root);
}
