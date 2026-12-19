using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The point-add experiment (program S; ARCHITECTURE 21.10): every implementation of IPointAddRangeQuery under
// addition run through one seeded script of a point addition then a range sum per position - the Fenwick tree (the
// baseline), the dedicated sum Fenwick tree, the segment tree, the dedicated sum segment tree and the bottom-up tree
// each made to accumulate, the square-root blocks, and the plain array. Construction is in every row.
// Its arms are generated from PointAddRangeQueryConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the query structure, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(PointAddRangeQueryConfigurations))]
public partial class PointAddImplementationBenchmarks
{
    private PointAddWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = PointAddWorkload.Build(Length);

    private int[] Values => _workload.Values;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TQuery>(TQuery configuration)
        where TQuery : IPointAddRangeQuery<int> =>
        PointAddRun.Of(configuration, _workload);
}
