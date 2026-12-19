using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Partitions;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The disjoint-sets experiment (program S; ARCHITECTURE 21.10): one script of unions and queries run over every
// implementation of IDisjointSets through one generic loop - the reachability partition over a growing graph, the
// union-find forest under five policy pairs, the forest in one array with its roots holding their sizes (beside the
// composed pair it fuses, size and full compression, so the row isolates the representation), quick-find and the
// hard-coded DisjointSet - against the same loop written directly over DisjointSet, the baseline, so the contract's
// own dispatch is a row of its own. Each arm
// builds its structure from the element count, so construction is in every row. The chain script is the union
// order that builds a path under naive linking. Quick-find relabels and the reachability partition walks a whole
// component on every find, so both grow quadratically; the sizes stay where they finish.
// Its arms are generated from DisjointSetsConfigurations (phase 5): one per configuration declared benchmarked, each
// through the contract template or the direct baseline's non-generic template, the declared baseline marked so; this
// class keeps the workload.
[ArmConfigurations(typeof(DisjointSetsConfigurations))]
public partial class DisjointSetsBenchmarks
{
    private DisjointSetsWorkload _workload = null!;

    [Params(UnionScript.RandomPairs, UnionScript.Chain)]
    public UnionScript Script { get; set; }

    [Params(1_000, 4_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = DisjointSetsWorkload.Build(Script, Count);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TSets>(TSets configuration)
        where TSets : IDisjointSets =>
        DisjointSetsRun.Of(configuration, _workload);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Direct(DisjointSet configuration) =>
        DisjointSetsRun.Direct(configuration, _workload);
}
