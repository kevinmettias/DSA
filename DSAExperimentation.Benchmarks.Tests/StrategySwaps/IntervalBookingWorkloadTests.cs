using DSAExperimentation.Benchmarks.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests.StrategySwaps;

// The booking workload: one booking per count, each nonempty and inside the universe.
public sealed partial class IntervalBookingWorkloadTests
{
    private const int Count = 50;

    [Fact]
    public void Build_OneBookingPerCount() => Assert.Equal(Count, IntervalBookingWorkload.Build(Count).Bookings.Length);

    [Fact]
    public void Build_EveryBookingIsNonemptyInsideTheUniverse()
    {
        var workload = IntervalBookingWorkload.Build(Count);

        Assert.All(workload.Bookings, booking => Assert.True(booking.Start >= 0 && booking.Start < booking.End && booking.End <= workload.Universe));
    }
}
