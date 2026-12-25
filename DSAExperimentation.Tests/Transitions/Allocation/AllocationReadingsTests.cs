using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// Four seats reserved, two released out of order and two reserved again: the reservations come back smallest first, and a
// bounded universe that is full grants nothing.
public sealed partial class AllocationReadingsTests
{
    [Fact]
    public void ReservationsOf_ReleasesOutOfOrder_ReservesTheSmallestFirst() =>
        Assert.Equal([1, 2, 3, 4, 1, 3], AllocationReadings.ReservationsOf(new SmallestFreeAllocator(1), [null, null, null, null, 3, 1, null, null]));

    [Fact]
    public void ReservationsOf_AFullBoundedUniverse_GrantsNoMore() =>
        Assert.Equal([0, 1], AllocationReadings.ReservationsOf(new BoundedAllocator(2), [null, null, null]));
}
