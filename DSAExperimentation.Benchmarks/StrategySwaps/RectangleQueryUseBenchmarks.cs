using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The rectangle totals alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// RectangleQueryImplementationBenchmarks' matrix and radii, each implementation built once in setup and only the block
// totals timed, so a row reads what a rectangle query costs apart from what building cost - the matrix prefix sums (the
// baseline), the row prefix sums, rows of prefix sums, the matrix Fenwick tree, rows of Fenwick trees, of dedicated sum
// Fenwick trees and of square-root blocks, and the scan. The build-and-use class less this one is the build's share,
// the share the record's "the two-dimensional Fenwick tree pays O(n log^2 n) to build" turns on.
// Its arms are generated from RectangleQueryConfigurations (phase 5): one per configuration declared benchmarked, each
// prepared once by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline marked so;
// this class keeps the workload.
[ArmConfigurations(typeof(RectangleQueryConfigurations))]
public partial class RectangleQueryUseBenchmarks
{
    private RectangleQueryWorkload _workload = null!;

    [Params(64, 256)]
    public int Side { get; set; }

    [Params(1, 16)]
    public int Radius { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = RectangleQueryWorkload.Build(Side);
        PrepareDeclaredConfigurations();
    }

    private int[][] Rows => _workload.Matrix;

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[][] Arm<TQuery>(TQuery configuration)
        where TQuery : IRectangleQuery<int> =>
        RectangleReadings.BlockTotals<TQuery, int>(configuration, Radius);
}
