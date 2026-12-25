using DSAExperimentation.Products.Sequences.SlidingWindow;
using DSAExperimentation.Relations.Maps.Bitwise;
using DSAExperimentation.Transformations.Codes;
using DSAExperimentation.Transformations.Sorting;

namespace DSAExperimentation.Tests.Transformations.Codes;

// W23: external merge sort matches in-memory sort; dictionary/RLE/delta/varint encodings round-trip;
// session windows split on gaps; roaring bitmap supports membership, removal and union.
public sealed class W23DataEngineeringTests
{
    [Fact]
    public void ExternalMergeSort_MatchesInMemorySort()
    {
        int[] values = [9, 3, 7, 1, 8, 2, 6, 4, 5, 0];
        var expected = values.Order().ToArray();
        Assert.Equal(expected, ExternalMergeSort.Sort(values, 3));
        Assert.Equal(expected, ExternalMergeSort.Sort(values, 2));
    }

    [Fact]
    public void ColumnarEncodings_RoundTrip()
    {
        int[] values = [4, 4, 4, 7, 9, 9];
        var (dictionary, indices) = ColumnarEncodings.DictionaryEncode(values);
        Assert.Equal(values, ColumnarEncodings.DictionaryDecode(dictionary, indices));
        Assert.Equal(values, ColumnarEncodings.RunLengthDecode(ColumnarEncodings.RunLengthEncode(values)));

        int[] sorted = [1, 4, 9, 15];
        Assert.Equal(sorted, ColumnarEncodings.DeltaDecode(ColumnarEncodings.DeltaEncode(sorted)));
        int[] varints = [0, 1, 127, 128, 300, 16384];
        Assert.Equal(varints, ColumnarEncodings.VarintDecode(ColumnarEncodings.VarintEncode(varints)));
    }

    [Fact]
    public void SessionWindows_SplitOnGaps_AndRoaringBitmapTracksMembership()
    {
        StreamEvent[] events =
        [
            new(0, 1), new(1, 2), new(10, 3), new(11, 4), new(30, 5),
        ];
        var sessions = StreamWindowing.Sessions(events, 5);

        Assert.Equal(3, sessions.Count);
        Assert.Equal([1, 2], sessions[0].Select(windowEvent => windowEvent.Value));
        Assert.Equal([3, 4], sessions[1].Select(windowEvent => windowEvent.Value));
        Assert.Equal([5], sessions[2].Select(windowEvent => windowEvent.Value));

        var first = new RoaringBitmap();
        var second = new RoaringBitmap();
        first.Add(1);
        first.Add(70000);
        second.Add(3);
        Assert.True(first.Contains(70000));
        Assert.False(first.Contains(2));
        Assert.True(first.Remove(1));
        Assert.Equal([3, 70000], first.Union(second).Values());
    }

    [Fact]
    public void EventTimeWatermark_AdvancesAndFlagsLateEvents()
    {
        var tracker = new EventTimeWatermark(allowedLateness: 5);
        Assert.Null(tracker.Current);

        Assert.False(tracker.Observe(100));
        Assert.Equal(95, tracker.Current);
        Assert.False(tracker.Observe(96));
        Assert.True(tracker.Observe(94));
        Assert.True(tracker.IsLate(94));
        Assert.False(tracker.IsLate(95));
        Assert.Equal(95, tracker.Current);
    }
}
