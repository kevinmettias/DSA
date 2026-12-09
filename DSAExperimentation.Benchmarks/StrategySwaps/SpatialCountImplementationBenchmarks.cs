using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range-counting experiment (program S; ARCHITECTURE 21.10): every implementation of IPointRectangleCounts run
// through one seeded script of a point then a rectangle per step - the k-d tree (the baseline), grid buckets of side
// 16, counts in the two-dimensional Fenwick tree, in the fixed row Fenwick trees and in the general rows over sum
// Fenwick trees, and the list. The grid counts build over the whole 256-square grid, so their preparation is fixed
// while the others' grows with the points; preparation is in every row.
public class SpatialCountImplementationBenchmarks
{
    private const int CellSide = 16;

    private SpatialCountWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Points { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = SpatialCountWorkload.Build(Points);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] KdTree() => SpatialCountRun.Of(new PointKdTree(), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Buckets() => SpatialCountRun.Of(new GridBuckets(CellSide), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInMatrixFenwick() =>
        SpatialCountRun.Of(new GridCounts<MatrixFenwickTree<int, Addition<int>>>(SpatialCountWorkload.Side, SpatialCountWorkload.Side, rows => new(rows)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInRowFenwick() =>
        SpatialCountRun.Of(new GridCounts<RowFenwickTrees<int, Addition<int>>>(SpatialCountWorkload.Side, SpatialCountWorkload.Side, rows => new(rows)), _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInSumFenwickRows() =>
        SpatialCountRun.Of(
            new GridCounts<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>>(SpatialCountWorkload.Side, SpatialCountWorkload.Side, rows => new(rows, row => new(row))),
            _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInSqrtBlockRows() =>
        SpatialCountRun.Of(
            new GridCounts<RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>>(SpatialCountWorkload.Side, SpatialCountWorkload.Side, rows => new(rows, row => new(row))),
            _workload);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Listed() => SpatialCountRun.Of(new PointList(), _workload);
}
