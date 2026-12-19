using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Bounded;
using DSAExperimentation.DataStructures.Graphs.Positional;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// What each arm of the right-to-left binary tree experiment pays to exist (program S; ARCHITECTURE 21.10), timed
// apart from the readings because the arms differ most in what they check when they are built: the dedicated tree
// copies two arrays and checks the shape - ranges, single parents, one root, reachability; the bounded tree does
// the same over its positions; the positional graph sorts its edges into runs, then checks positions and the full
// shape; the positional DAG sorts the same runs and proves acyclicity with the library's topological sort, so its
// configuration skips the reachability walk - the check moved upstream rather than disappearing; the slot-tree
// arms pay for the arena form's own validation - the configuration over it is a struct holding the form, which
// costs nothing more - and the linked arm then for one node per vertex. Every arm starts
// from its own input form, made while the workload is built, and answers the root its check found. The dedicated
// tree is the baseline. The measured rows are recorded in the decision log (§17.10).
// Its arms are generated from RightToLeftBinaryTreeConstructionConfigurations (phase 5): one per configuration
// declared benchmarked, each Arm over the build strategy, the declared baseline marked so; this class keeps the
// workload.
[ArmConfigurations(typeof(RightToLeftBinaryTreeConstructionConfigurations))]
public partial class RightToLeftBinaryTreeConstructionBenchmarks
{
    private RightToLeftBinaryTreeWorkload _workload = null!;

    [Params(BinaryTreeShape.Balanced, BinaryTreeShape.Skewed)]
    public BinaryTreeShape Shape { get; set; }

    [Params(1_000, 100_000)]
    public int NodeCount { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RightToLeftBinaryTreeWorkload.Build(Shape, NodeCount);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation)]
    private int Arm<TStrategy>(TStrategy configuration)
        where TStrategy : struct, RightToLeftBinaryTreeConstructionConfigurations.IBuildStrategy<TStrategy> =>
        TStrategy.Root(
            configuration,
            _workload.Left,
            _workload.Right,
            _workload.Positions,
            _workload.Values,
            _workload.VertexCount,
            _workload.Edges);
}
