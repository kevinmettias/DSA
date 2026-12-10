using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Associative.Intervals;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The interval-overlap experiment (program S; ARCHITECTURE 21.10): every implementation of IIntervalOverlaps run
// through IntervalReadings.AcceptedBookings over one seeded calendar - the merged sorted array (the baseline), the
// interval search tree, coverage counts in the range Fenwick tree, the dedicated sum range tree and the lazy segment
// tree, and the scanned list. The coverage arms build counts over the whole universe, so their preparation grows
// with the universe rather than with the bookings; preparation is in every row. IntervalOverlapUseBenchmarks asks the
// calendars this class fills, with the preparation and the additions moved to setup.
public class IntervalOverlapImplementationBenchmarks
{
    private IntervalBookingWorkload _workload = null!;

    [Params(1_000, 10_000)]
    public int Bookings { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = IntervalBookingWorkload.Build(Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public bool[] Merged() => IntervalReadings.AcceptedBookings(new IntervalSet<int>(), _workload.Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] Tree() => IntervalReadings.AcceptedBookings(new IntervalSearchTreeOverlaps(new Random(IntervalBookingWorkload.TreeSeed)), _workload.Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInRangeFenwick() =>
        IntervalReadings.AcceptedBookings(new CoverageOverlaps<RangeFenwickTree<long, Addition<long>>>(_workload.Universe, length => new(length)), _workload.Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInSumRangeFenwick() =>
        IntervalReadings.AcceptedBookings(new CoverageOverlaps<SumRangeFenwickTree<long>>(_workload.Universe, length => new(length)), _workload.Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInLazySegment() =>
        IntervalReadings.AcceptedBookings(new CoverageOverlaps<LazySumSegmentTree<long>>(_workload.Universe, length => new(length)), _workload.Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInDifferenceTrees() =>
        IntervalReadings.AcceptedBookings(
            new CoverageOverlaps<DifferenceTrees<long, SumFenwickTree<long>>>(_workload.Universe, length => new(length, count => new(count))), _workload.Bookings);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] Listed() => IntervalReadings.AcceptedBookings(new IntervalList<int>(), _workload.Bookings);
}
