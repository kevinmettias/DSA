using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Capabilities.Intervals;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Intervals;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The interval-overlap experiment (program S; ARCHITECTURE 21.10): every implementation of IIntervalOverlaps run
// through IntervalReadings.AcceptedBookings over one seeded calendar - the merged sorted array (the baseline), the
// interval search tree, coverage counts in the range Fenwick tree, the dedicated sum range tree and the lazy segment
// tree, and the scanned list. The coverage arms build counts over the whole universe, so their preparation grows
// with the universe rather than with the bookings; preparation is in every row. IntervalOverlapUseBenchmarks asks the
// calendars this class fills, with the preparation and the additions moved to setup.
// Its arms are generated from IntervalOverlapConfigurations (phase 5): one per configuration declared benchmarked,
// each Arm over the interval collection, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(IntervalOverlapConfigurations))]
public partial class IntervalOverlapImplementationBenchmarks
{
    private const int TreeSeed = IntervalBookingWorkload.TreeSeed;

    private IntervalBookingWorkload _workload = null!;

    [Params(1_000, 10_000)]
    public int Bookings { get; set; }

    [GlobalSetup]
    public void Setup() => _workload = IntervalBookingWorkload.Build(Bookings);

    private int Universe => _workload.Universe;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private bool[] Arm<TIntervals>(TIntervals configuration)
        where TIntervals : IIntervalOverlaps<int> =>
        IntervalReadings.AcceptedBookings(configuration, _workload.Bookings);
}
