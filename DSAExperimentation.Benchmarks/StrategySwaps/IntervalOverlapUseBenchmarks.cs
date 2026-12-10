using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Associative.Intervals;
using DSAExperimentation.DataStructures.Capabilities.Intervals;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Segment;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The overlap queries alone (the review of 2026-12-09, its lifecycle stages; ARCHITECTURE 21.15):
// IntervalOverlapImplementationBenchmarks' calendar, each implementation of IIntervalOverlaps built and given the
// calendar's accepted bookings once in setup, and only the questions timed - as many probes as bookings, drawn by
// the workload under another seed - so a row reads what asking costs apart from what building and adding cost: the
// merged sorted array (the baseline), the interval search tree, coverage counts in the range Fenwick tree, the
// dedicated sum range tree, the lazy segment tree and the difference trees, and the scanned list. The bookings
// themselves would make a degenerate probe set: each one overlaps itself or the accepted booking that refused it. The
// build-and-use class interleaves additions and questions against a growing calendar; this one asks the finished
// calendar, so the two answer different questions and their difference is the preparation and the additions together -
// the share the record's "the merged array paying O(n) shifts per insertion" and the coverage arms' preparation over
// the universe turn on.
public class IntervalOverlapUseBenchmarks
{
    private const int ProbeSeed = 2_729;

    private IntervalBookingWorkload _workload = null!;
    private (int Start, int End)[] _probes = [];
    private IntervalSet<int> _merged = null!;
    private IntervalSearchTreeOverlaps _tree = null!;
    private CoverageOverlaps<RangeFenwickTree<long, Addition<long>>> _inRangeFenwick = null!;
    private CoverageOverlaps<SumRangeFenwickTree<long>> _inSumRangeFenwick = null!;
    private CoverageOverlaps<LazySumSegmentTree<long>> _inLazySegment = null!;
    private CoverageOverlaps<DifferenceTrees<long, SumFenwickTree<long>>> _inDifferenceTrees = null!;
    private IntervalList<int> _listed = null!;

    [Params(1_000, 10_000)]
    public int Bookings { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = IntervalBookingWorkload.Build(Bookings);
        _probes = IntervalBookingWorkload.Build(Bookings, ProbeSeed).Bookings;
        FillCalendars(_workload.Universe);
    }

    // Each implementation built and run over the calendar ahead of the timing, the coverage arms' counts spanning the
    // universe.
    private void FillCalendars(int universe)
    {
        _merged = Filled(new IntervalSet<int>());
        _tree = Filled(new IntervalSearchTreeOverlaps(new Random(IntervalBookingWorkload.TreeSeed)));
        _inRangeFenwick = Filled(new CoverageOverlaps<RangeFenwickTree<long, Addition<long>>>(universe, length => new(length)));
        _inSumRangeFenwick = Filled(new CoverageOverlaps<SumRangeFenwickTree<long>>(universe, length => new(length)));
        _inLazySegment = Filled(new CoverageOverlaps<LazySumSegmentTree<long>>(universe, length => new(length)));
        _inDifferenceTrees = Filled(new CoverageOverlaps<DifferenceTrees<long, SumFenwickTree<long>>>(universe, length => new(length, count => new(count))));
        _listed = Filled(new IntervalList<int>());
    }

    // Runs the calendar over a collection, which keeps the accepted bookings, answering it.
    private TCalendar Filled<TCalendar>(TCalendar calendar)
        where TCalendar : IIntervalOverlaps<int>
    {
        IntervalReadings.AcceptedBookings(calendar, _workload.Bookings);

        return calendar;
    }

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public bool[] Merged() => OverlapsOf(_merged);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] Tree() => OverlapsOf(_tree);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInRangeFenwick() => OverlapsOf(_inRangeFenwick);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInSumRangeFenwick() => OverlapsOf(_inSumRangeFenwick);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInLazySegment() => OverlapsOf(_inLazySegment);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] CoverageInDifferenceTrees() => OverlapsOf(_inDifferenceTrees);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public bool[] Listed() => OverlapsOf(_listed);

    // Whether each half-open probe overlaps the finished calendar, asked as the closed interval the calendar adds.
    private bool[] OverlapsOf<TCalendar>(TCalendar calendar)
        where TCalendar : IIntervalOverlaps<int>
    {
        var overlaps = new bool[_probes.Length];

        for (var index = 0; index < overlaps.Length; index++)
        {
            var (start, end) = _probes[index];
            overlaps[index] = calendar.HasOverlap(start, end - 1);
        }

        return overlaps;
    }
}
