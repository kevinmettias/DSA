using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The static rectangle experiment (program S; ARCHITECTURE 21.10): every implementation of IRectangleQuery built
// from one matrix and read by RectangleReadings.BlockTotals, one rectangle per cell - the dedicated matrix prefix
// sums (the baseline), the prefix sums composed a row at a time both fixed and through the general rows, the
// two-dimensional Fenwick tree, the Fenwick trees composed a row at a time fixed and through the general rows over
// either tree and square-root blocks, and the scan. Preparation is in every row, so the trees' builds stand against
// the scan's copy; the radius sets the rectangles' height, which the row-composed arms pay per row and the scan per
// cell.
// Its arms are generated from RectangleQueryConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the query structure, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(RectangleQueryConfigurations))]
public partial class RectangleQueryImplementationBenchmarks
{
    private RectangleQueryWorkload _workload = null!;

    [Params(64, 256)]
    public int Side { get; set; }

    [Params(1, 16)]
    public int Radius { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = RectangleQueryWorkload.Build(Side);

    private int[][] Rows => _workload.Matrix;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[][] Arm<TQuery>(TQuery configuration)
        where TQuery : IRectangleQuery<int> =>
        RectangleReadings.BlockTotals<TQuery, int>(configuration, Radius);
}
