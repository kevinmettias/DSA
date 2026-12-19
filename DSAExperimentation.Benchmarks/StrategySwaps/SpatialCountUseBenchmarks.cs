using DSAExperimentation.DataStructures.Capabilities.Spatial;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Spatial;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range counts alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// SpatialCountImplementationBenchmarks' points and rectangles, each counter built and given every point once in setup
// and only the counts timed, so a row reads what a rectangle query costs apart from what building the counter and
// adding the points cost - the k-d tree (the baseline), the grid buckets, the counts in a matrix Fenwick tree, in rows
// of Fenwick trees, of dedicated sum Fenwick trees and of square-root blocks, and the listed points. The build-and-use
// class interleaves additions and counts; this one counts the full set, so the two answer different questions and
// their difference is the build and the additions together - the share the record's "its build over the whole grid is
// fixed" turns on.
// Its arms are generated from PointRectangleCountsConfigurations (phase 5): one per configuration declared benchmarked,
// each prepared and filled by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline
// marked so; this class keeps the workload and the fill.
[ArmConfigurations(typeof(PointRectangleCountsConfigurations))]
public partial class SpatialCountUseBenchmarks
{
    private const int CellSide = 16;
    private const int Side = SpatialCountWorkload.Side;

    private SpatialCountWorkload _workload = null!;

    [Params(1_000, 16_000)]
    public int Points { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = SpatialCountWorkload.Build(Points);
        PrepareDeclaredConfigurations();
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

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private int[] Arm<TPoints>(TPoints configuration)
        where TPoints : IPointRectangleCounts =>
        CountsOf(configuration);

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
