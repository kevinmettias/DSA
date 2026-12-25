using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Associative.Intervals;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Algorithms.Associative;

// LC 729's example - a booking accepted, one overlapping it refused, one starting where the first ends accepted - and
// one ending where an accepted one starts, answered alike by four interval collections: a booking is half-open.
public sealed partial class IntervalReadingsTests
{
    private const int Universe = 40;
    private const int TreeSeed = 5;

    private static readonly (int Start, int End)[] Bookings = [(10, 20), (15, 25), (20, 30)];
    private static readonly bool[] Accepted = [true, false, true];
    private static readonly (int Start, int End)[] Touching = [(10, 20), (5, 10)];
    private static readonly bool[] BothAccepted = [true, true];

    [Fact]
    public void AcceptedBookings_TheExample_RefusesOnlyTheOverlap() => Assert.All(UnderEveryArm(Bookings), answers => Assert.Equal(Accepted, answers));

    [Fact]
    public void AcceptedBookings_ABookingEndingWhereAnotherStarts_IsAccepted() =>
        Assert.All(UnderEveryArm(Touching), answers => Assert.Equal(BothAccepted, answers));

    private static bool[][] UnderEveryArm((int Start, int End)[] bookings) =>
    [
        IntervalReadings.AcceptedBookings(new IntervalSet<int>(), bookings),
        IntervalReadings.AcceptedBookings(new IntervalSearchTreeOverlaps(new Random(TreeSeed)), bookings),
        IntervalReadings.AcceptedBookings(new CoverageOverlaps<SumRangeFenwickTree<long>>(Universe, length => new(length)), bookings),
        IntervalReadings.AcceptedBookings(new IntervalList<int>(), bookings),
    ];
}
