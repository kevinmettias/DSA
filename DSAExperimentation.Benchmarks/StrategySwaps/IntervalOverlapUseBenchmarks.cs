using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Capabilities.Intervals;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Intervals;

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
// Its arms are generated from IntervalOverlapConfigurations (phase 5): one per configuration declared benchmarked,
// each prepared and filled by PrepareDeclaredConfigurations and read from its field by the arm, the declared baseline
// marked so; this class keeps the workload and the fill.
[ArmConfigurations(typeof(IntervalOverlapConfigurations))]
public partial class IntervalOverlapUseBenchmarks
{
    private const int ProbeSeed = 2_729;
    private const int TreeSeed = IntervalBookingWorkload.TreeSeed;

    private IntervalBookingWorkload _workload = null!;
    private (int Start, int End)[] _probes = [];

    [Params(1_000, 10_000)]
    public int Bookings { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _workload = IntervalBookingWorkload.Build(Bookings);
        _probes = IntervalBookingWorkload.Build(Bookings, ProbeSeed).Bookings;
        PrepareDeclaredConfigurations();
    }

    private int Universe => _workload.Universe;

    // Runs the calendar over a collection, which keeps the accepted bookings, answering it.
    private TCalendar Filled<TCalendar>(TCalendar calendar)
        where TCalendar : IIntervalOverlaps<int>
    {
        IntervalReadings.AcceptedBookings(calendar, _workload.Bookings);

        return calendar;
    }

    [ArmTemplate(Prepared = true)]
    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TCalendar>(TCalendar configuration)
        where TCalendar : IIntervalOverlaps<int> =>
        OverlapsOf(configuration);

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
