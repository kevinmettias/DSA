using DSAExperimentation.DataStructures.Capabilities.Spatial;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Spatial;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range-counting experiment (program S; ARCHITECTURE 21.10): every implementation of IPointRectangleCounts run
// through one seeded script of a point then a rectangle per step - the k-d tree (the baseline), grid buckets of side
// 16, counts in the two-dimensional Fenwick tree, in the fixed row Fenwick trees, in the general rows over sum Fenwick
// trees and square-root blocks, and the list. The grid counts build over the whole 256-square grid, so their
// preparation is fixed while the others' grows with the points; preparation is in every row.
// Its arms are generated from PointRectangleCountsConfigurations (phase 5): one per configuration declared
// benchmarked, each Arm over the counter, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(PointRectangleCountsConfigurations))]
public partial class SpatialCountImplementationBenchmarks
{
    private const int CellSide = 16;
    private const int Side = SpatialCountWorkload.Side;

    private SpatialCountWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Points { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = SpatialCountWorkload.Build(Points);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TCounter>(TCounter configuration)
        where TCounter : IPointRectangleCounts =>
        SpatialCountRun.Of(configuration, _workload);
}
