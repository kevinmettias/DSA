namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Seeded half-open bookings over a universe ten points per booking wide, each a few points long (program S). Built
// while the workload is made, outside any timed call. Another seed draws other bookings over the same universe, which
// the use-only twin asks as probes.
internal sealed class IntervalBookingWorkload(int universe, (int Start, int End)[] bookings)
{
    // The seed the interval search tree's priorities draw from, shared so the experiment and its twin build one tree.
    public const int TreeSeed = 31;

    private const int Seed = 729;
    private const int PointsPerBooking = 10;
    private const int LongestBooking = 20;

    public int Universe { get; } = universe;

    public (int Start, int End)[] Bookings { get; } = bookings;

    public static IntervalBookingWorkload Build(int count) => Build(count, Seed);

    public static IntervalBookingWorkload Build(int count, int seed)
    {
        var random = new Random(seed);
        var universe = count * PointsPerBooking;
        var bookings = Enumerable.Range(0, count).Select(_ => random.Next(universe - LongestBooking)).Select(start => (start, start + random.Next(1, LongestBooking + 1))).ToArray();

        return new(universe, bookings);
    }
}
