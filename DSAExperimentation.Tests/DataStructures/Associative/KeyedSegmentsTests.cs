using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

public sealed partial class KeyedSegmentsTests
{
    [Fact]
    public void PlaceFirst_UnderRandomMoves_KeepsTheOrderOfPlainLists()
    {
        var segments = new KeyedSegments<int>(3);
        var lists = new[] { new List<int>(), new List<int>(), new List<int>() };
        var random = new Random(47);

        for (var step = 0; step < 4000; step++)
        {
            var key = random.Next(20);
            var segment = random.Next(3);
            var holder = Array.FindIndex(lists, list => list.Contains(key));

            switch (random.Next(4))
            {
                case 0:
                    Assert.Equal(holder >= 0, segments.Remove(key));
                    Array.ForEach(lists, list => list.Remove(key));
                    break;
                case 1 when lists[segment].Count > 0:
                    Assert.Equal(lists[segment][0], segments.LastOf(segment));
                    Assert.Equal(lists[segment][0], segments.TakeLast(segment));
                    lists[segment].RemoveAt(0);
                    break;
                default:
                    segments.PlaceFirst(key, segment);
                    Array.ForEach(lists, list => list.Remove(key));
                    lists[segment].Add(key);
                    break;
            }

            holder = Array.FindIndex(lists, list => list.Contains(key));
            Assert.Equal(holder >= 0, segments.TryFind(key, out var found));
            Assert.Equal(Math.Max(0, holder), found);
            Assert.Equal(lists.Select(list => list.Count), Enumerable.Range(0, 3).Select(segments.CountOf));
            Assert.Equal(lists.Sum(list => list.Count), segments.Count);
        }
    }

    [Fact]
    public void LastOf_AnEmptySegment_Throws()
    {
        var segments = new KeyedSegments<string>(2);
        segments.PlaceFirst("a", 1);

        Assert.Throws<InvalidOperationException>(() => segments.LastOf(0));
        Assert.Throws<InvalidOperationException>(() => segments.TakeLast(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new KeyedSegments<string>(0));
    }
}
