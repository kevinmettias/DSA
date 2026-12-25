using DSAExperimentation.Algorithms.Sequences;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Algorithms.Sequences;

// LC 1109's example, its bookings made zero-based, answered alike by every range-add range query.
public sealed partial class RangeAdditionReadingsTests
{
    private const int Flights = 5;

    private static readonly (int Left, int Right, long Delta)[] Bookings = [(0, 1, 10), (1, 2, 20), (1, 4, 25)];
    private static readonly long[] Seats = [10, 55, 45, 25, 25];

    [Fact]
    public void TotalsAfter_TheExamplesBookings_IsEachFlightsSeats() =>
        Assert.All(UnderEveryArm(), totals => Assert.Equal(Seats, totals));

    [Fact]
    public void TotalsAfter_NoBookings_IsAllZero() =>
        Assert.Equal(new long[Flights], RangeAdditionReadings.TotalsAfter<RangeAddArray<long>, long>(new(Flights), []));

    private static long[][] UnderEveryArm() =>
    [
        RangeAdditionReadings.TotalsAfter<RangeFenwickTree<long, Addition<long>>, long>(new(Flights), Bookings),
        RangeAdditionReadings.TotalsAfter<LazySumSegmentTree<long>, long>(new(Flights), Bookings),
        RangeAdditionReadings.TotalsAfter<DifferenceTrees<long, FenwickTree<long, Addition<long>>>, long>(new(Flights, count => new(count)), Bookings),
        RangeAdditionReadings.TotalsAfter<DifferenceTrees<long, SumFenwickTree<long>>, long>(new(Flights, count => new(count)), Bookings),
        RangeAdditionReadings.TotalsAfter<SumRangeFenwickTree<long>, long>(new(Flights), Bookings),
        RangeAdditionReadings.TotalsAfter<RangeAddArray<long>, long>(new(Flights), Bookings),
    ];
}
