using DSAExperimentation.Products.Sequences.SlidingWindow;

namespace DSAExperimentation.Tests.Products.Sequences.SlidingWindow;

// A window of a span starting at s holds the times s <= t < s + span, and windows start at every multiple
// of the slide, below zero as well as above it. The expected windows are listed from that definition.
public sealed class StreamWindowingTests
{
    [Fact]
    public void Tumbling_ATimeBeforeZero_FallsInTheWindowBelowZero()
    {
        var windows = StreamWindowing.Tumbling([new(-1, 1), new(-10, 2), new(-11, 3), new(0, 4), new(9, 5)], 10);

        Assert.Equal([-20L, -10L, 0L], windows.Keys.Order());
        Assert.Equal([3], windows[-20].Select(item => item.Value));
        Assert.Equal([1, 2], windows[-10].Select(item => item.Value));
        Assert.Equal([4, 5], windows[0].Select(item => item.Value));
    }

    [Fact]
    public void Sliding_EachEvent_IsInSpanOverSlideWindows()
    {
        var windows = StreamWindowing.Sliding([new(3, 1), new(12, 2)], 10, 5);

        Assert.Equal([-5L, 0L, 5L, 10L], windows.Keys.Order());
        Assert.Equal([1], windows[-5].Select(item => item.Value));
        Assert.Equal([1], windows[0].Select(item => item.Value));
        Assert.Equal([2], windows[5].Select(item => item.Value));
        Assert.Equal([2], windows[10].Select(item => item.Value));
    }

    [Theory]
    [InlineData(4, 3)]
    [InlineData(3, 3)]
    [InlineData(2, 5)]
    [InlineData(7, 2)]
    public void Sliding_AnySpanAndSlide_HoldsExactlyTheTimesOfEachWindow(int span, int slide)
    {
        var events = Enumerable.Range(-15, 31).Select(time => new StreamEvent(time, time)).ToList();
        var windows = StreamWindowing.Sliding(events, span, slide);

        for (var start = -60; start <= 60; start += slide)
        {
            var aligned = (long)Math.Floor((double)start / slide) * slide;
            var expected = events.Where(item => item.Timestamp >= aligned && item.Timestamp < aligned + span).ToList();
            Assert.Equal(expected, windows.TryGetValue(aligned, out var window) ? window : []);
        }
    }

    [Fact]
    public void Sliding_ATimeInMilliseconds_DoesNotWalkUpFromZero()
    {
        const long Time = 1_700_000_000_123_456_789;

        Assert.Equal(Time, Assert.Single(StreamWindowing.Sliding([new(Time, 1)], 1, 1)).Key);
    }
}
