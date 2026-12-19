using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The dynamic rectangle experiment (program S; ARCHITECTURE 21.10): every implementation of IPointAddRectangleQuery
// built from one matrix and run through one seeded script of a cell's delta then a rectangle's total per step - the
// two-dimensional Fenwick tree (the baseline), the Fenwick trees composed a row at a time fixed and through the
// general rows over either tree, and the scan, whose O(1) update stands against its O(area) query.
// Its arms are generated from PointAddRectangleQueryConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the query structure, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(PointAddRectangleQueryConfigurations))]
public partial class PointAddRectangleQueryBenchmarks
{
    private RectangleQueryWorkload _workload = null!;

    [Params(64, 256)]
    public int Side { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RectangleQueryWorkload.Build(Side);

    private int[][] Rows => _workload.Matrix;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TQuery>(TQuery configuration)
        where TQuery : IPointAddRectangleQuery<int> =>
        RectangleQueryRun.Of(configuration, _workload);
}
