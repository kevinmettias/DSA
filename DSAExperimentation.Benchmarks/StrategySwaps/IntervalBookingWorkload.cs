namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Seeded half-open bookings over a universe ten points per booking wide, each a few points long (program S). Built
// while the workload is made, outside any timed call.
internal sealed class IntervalBookingWorkload(int universe, (int Start, int End)[] bookings)
{
    private const int Seed = 729;
    private const int PointsPerBooking = 10;
    private const int LongestBooking = 20;

    public int Universe { get; } = universe;

    public (int Start, int End)[] Bookings { get; } = bookings;

    public static IntervalBookingWorkload Build(int count)
    {
        var random = new Random(Seed);
        var universe = count * PointsPerBooking;
        var bookings = Enumerable.Range(0, count).Select(_ => random.Next(universe - LongestBooking)).Select(start => (start, start + random.Next(1, LongestBooking + 1))).ToArray();

        return new(universe, bookings);
    }
}
