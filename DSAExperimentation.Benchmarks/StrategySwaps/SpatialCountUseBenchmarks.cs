using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.DataStructures.Capabilities.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range counts alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// SpatialCountImplementationBenchmarks' points and rectangles, each counter built and given every point once in setup
// and only the counts timed, so a row reads what a rectangle query costs apart from what building the counter and
// adding the points cost - the k-d tree (the baseline), the grid buckets, the counts in a matrix Fenwick tree, in rows
// of Fenwick trees, of dedicated sum Fenwick trees and of square-root blocks, and the listed points. The build-and-use
// class interleaves additions and counts; this one counts the full set, so the two answer different questions and
// their difference is the build and the additions together - the share the record's "its build over the whole grid is
// fixed" turns on.
public class SpatialCountUseBenchmarks
{
    private const int CellSide = 16;
    private const int Side = SpatialCountWorkload.Side;

    private SpatialCountWorkload _workload = null!;
    private PointKdTree _kdTree = null!;
    private GridBuckets _buckets = null!;
    private GridCounts<MatrixFenwickTree<int, Addition<int>>> _inMatrixFenwick = null!;
    private GridCounts<RowFenwickTrees<int, Addition<int>>> _inRowFenwick = null!;
    private GridCounts<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>> _inSumFenwickRows = null!;
    private GridCounts<RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>> _inSqrtBlockRows = null!;
    private PointList _listed = null!;

    [Params(1_000, 16_000)]
    public int Points { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = SpatialCountWorkload.Build(Points);
        _kdTree = Filled(new PointKdTree());
        _buckets = Filled(new GridBuckets(CellSide));
        _inMatrixFenwick = Filled(new GridCounts<MatrixFenwickTree<int, Addition<int>>>(Side, Side, rows => new(rows)));
        _inRowFenwick = Filled(new GridCounts<RowFenwickTrees<int, Addition<int>>>(Side, Side, rows => new(rows)));
        _inSumFenwickRows = Filled(
            new GridCounts<RowPointAddRangeQueries<int, Addition<int>, SumFenwickTree<int>>>(Side, Side, rows => new(rows, row => new(row))));
        _inSqrtBlockRows = Filled(
            new GridCounts<RowPointAddRangeQueries<int, Addition<int>, SqrtBlocks<int, Addition<int>>>>(Side, Side, rows => new(rows, row => new(row))));
        _listed = Filled(new PointList());
    }

    // Gives a counter every point of the workload, answering it.
    private TPoints Filled<TPoints>(TPoints counts)
        where TPoints : IPointRectangleCounts
    {
        foreach (var (x, y) in _workload.Points)
        {
            counts.Add(x, y);
        }

        return counts;
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int[] KdTree() => CountsOf(_kdTree);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Buckets() => CountsOf(_buckets);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInMatrixFenwick() => CountsOf(_inMatrixFenwick);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInRowFenwick() => CountsOf(_inRowFenwick);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInSumFenwickRows() => CountsOf(_inSumFenwickRows);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] CountsInSqrtBlockRows() => CountsOf(_inSqrtBlockRows);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int[] Listed() => CountsOf(_listed);

    // Every rectangle's count over the full point set.
    private int[] CountsOf<TPoints>(TPoints counts)
        where TPoints : IPointRectangleCounts
    {
        var answers = new int[_workload.Rectangles.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            var (minX, minY, maxX, maxY) = _workload.Rectangles[step];
            answers[step] = counts.CountIn(minX, minY, maxX, maxY);
        }

        return answers;
    }
}
