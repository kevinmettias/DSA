using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Ancestry;
using DSAExperimentation.DataStructures.Capabilities.Ancestry;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Ancestry;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The lowest-common-ancestor experiment (program S; ARCHITECTURE 21.10): one seeded list of node pairs, one per node,
// measured through AncestryReadings over every implementation of ILowestCommonAncestors - the tour hard-wired to its
// segment tree (the baseline, PreOrderLowestCommonAncestor), the tour's range minimum in that same recursive segment
// tree injected - which isolates the hard-wiring from the component - and in a sparse table and a bottom-up segment
// tree, the jump pointers, and the climb - over a shallow random tree and a chain. The tour is laid
// out in setup; each row prepares its structure from it inside the timed call, and LowestCommonAncestorUseBenchmarks
// times the same rows with the preparation moved to setup. The climb costs a chain's depth a pair, which bounds the
// sizes.
// Its arms are generated from LowestCommonAncestorConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the oracle, the declared baseline marked so; this class keeps the workload and tour.
[ArmConfigurations(typeof(LowestCommonAncestorConfigurations))]
public partial class LowestCommonAncestorBenchmarks
{
    private PreOrderTour _tour = null!;
    private (int First, int Second)[] _pairs = [];

    [Params(RootedTreeShape.Random, RootedTreeShape.Chain)]
    public RootedTreeShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Nodes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var workload = AncestryWorkload.Build(Shape, Nodes);
        (_tour, _pairs) = (workload.Tour, workload.Pairs);
    }

    private PreOrderTour Tour => _tour;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TAncestors>(TAncestors configuration)
        where TAncestors : ILowestCommonAncestors =>
        AncestryReadings.DistancesOf(configuration, _tour, _pairs);
}
