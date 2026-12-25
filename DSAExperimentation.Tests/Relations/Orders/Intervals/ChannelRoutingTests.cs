using DSAExperimentation.Relations.Orders.Intervals;

namespace DSAExperimentation.Tests.Relations.Orders.Intervals;

// Left-edge channel routing.
public sealed class ChannelRoutingTests
{
    [Fact]
    public void AssignTracks_ReusesTracksWhenIntervalsDoNotOverlap()
    {
        (int Start, int End)[] intervals = [(0, 2), (1, 3), (4, 5)];
        var tracks = ChannelRouting.AssignTracks(intervals);

        Assert.Equal(2, ChannelRouting.TrackCount(intervals));
        Assert.Equal([0, 1, 0], tracks);
    }
}
