using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Ancestry;
using DSAExperimentation.DataStructures.Capabilities.Ancestry;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Ancestry;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The ancestor queries alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// LowestCommonAncestorBenchmarks' trees and pairs, every implementation of ILowestCommonAncestors prepared from the
// tour once in setup and only AncestryReadings timed, so a row reads what answering one pair per node costs apart from
// what preparing the structure cost - the tour hard-wired to its segment tree (the baseline), the tour over the
// recursive segment tree, the sparse table and the bottom-up segment tree, the jump pointers and the climb. The
// reading's own pass over the tour for the depths is in every row alike. The build-and-use class less this one is each
// structure's preparation, which that class's ratios, at one pair per node, do not separate from its queries.
// Its arms are generated from LowestCommonAncestorConfigurations (phase 5): one per configuration declared benchmarked,
// each prepared once by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline marked
// so; this class keeps the workload.
[ArmConfigurations(typeof(LowestCommonAncestorConfigurations))]
public partial class LowestCommonAncestorUseBenchmarks
{
    private AncestryWorkload _workload = null!;

    [Params(RootedTreeShape.Random, RootedTreeShape.Chain)]
    public RootedTreeShape Shape { get; set; }

    [Params(1_000, 10_000)]
    public int Nodes { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = AncestryWorkload.Build(Shape, Nodes);
        PrepareDeclaredConfigurations();
    }

    private PreOrderTour Tour => _workload.Tour;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TAncestors>(TAncestors configuration)
        where TAncestors : ILowestCommonAncestors =>
        AncestryReadings.DistancesOf(configuration, _workload.Tour, _workload.Pairs);
}
