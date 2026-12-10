using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The booking workload: one booking per count, each nonempty and inside the universe, and another seed drawing other
// bookings over the same universe.
public sealed partial class IntervalBookingWorkloadTests
{
    private const int Count = 50;
    private const int OtherSeed = 7;

    [Fact]
    public void Build_OneBookingPerCount() => Assert.Equal(Count, IntervalBookingWorkload.Build(Count).Bookings.Length);

    [Fact]
    public void Build_EveryBookingIsNonemptyInsideTheUniverse()
    {
        var workload = IntervalBookingWorkload.Build(Count);

        Assert.All(workload.Bookings, booking => Assert.True(booking.Start >= 0 && booking.Start < booking.End && booking.End <= workload.Universe));
    }

    [Fact]
    public void Build_AnotherSeed_DrawsOtherBookingsOverTheSameUniverse()
    {
        var (usual, other) = (IntervalBookingWorkload.Build(Count), IntervalBookingWorkload.Build(Count, OtherSeed));

        Assert.Equal(usual.Universe, other.Universe);
        Assert.NotEqual(usual.Bookings, other.Bookings);
    }
}
