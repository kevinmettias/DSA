using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The review's search-tree family, the interval configuration: closed-interval overlap answered from
// the subtree maximum end. A brute-force scan decides every random query.
public sealed partial class IntervalSearchTreeTests
{
    [Fact]
    public void TryFindOverlap_FindsAnOverlappingIntervalAndRefusesTheGap()
    {
        var tree = new IntervalSearchTree<string>(new Random(20261205));
        tree.Insert(1, 5, "a");
        tree.Insert(6, 9, "b");

        Assert.True(tree.TryFindOverlap(4, 4, out var atFour));
        Assert.Equal("a", atFour);
        Assert.True(tree.TryFindOverlap(5, 6, out var atBoundary));
        Assert.Contains(atBoundary, new[] { "a", "b" });
        Assert.False(tree.TryFindOverlap(10, 12, out _));
    }

    [Fact]
    public void TryFindOverlap_RandomQueries_MatchABruteForceScan()
    {
        var random = new Random(7);
        var tree = new IntervalSearchTree<int>(new Random(8));
        var intervals = new List<(int Start, int End, int Value)>();

        for (var step = 0; step < 200; step++)
        {
            var start = random.Next(0, 60);
            var end = start + random.Next(0, 10);
            var value = step;
            tree.Insert(start, end, value);
            intervals.Add((start, end, value));
        }

        for (var sample = 0; sample < 300; sample++)
        {
            var start = random.Next(0, 70);
            var end = start + random.Next(0, 8);
            var expected = intervals
                .Where(interval => interval.Start <= end && start <= interval.End)
                .Select(interval => interval.Value)
                .ToHashSet();

            var found = tree.TryFindOverlap(start, end, out var value);

            Assert.Equal(expected.Count > 0, found);

            if (found)
            {
                Assert.Contains(value, expected);
            }
        }
    }

    [Fact]
    public void Insert_ReversedInterval_Throws()
    {
        var tree = new IntervalSearchTree<int>(new Random(9));

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Insert(5, 4, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.TryFindOverlap(5, 4, out _));
    }

    [Fact]
    public void EmptyTree_FindsNothing()
    {
        var tree = new IntervalSearchTree<int>(new Random(10));

        Assert.Equal(0, tree.Count);
        Assert.False(tree.TryFindOverlap(0, 100, out _));
    }

    [Fact]
    public void ZeroLengthIntervals_OverlapAtTheirPoint()
    {
        var tree = new IntervalSearchTree<int>(new Random(11));
        tree.Insert(3, 3, 42);

        Assert.True(tree.TryFindOverlap(3, 3, out var value));
        Assert.Equal(42, value);
        Assert.False(tree.TryFindOverlap(2, 2, out _));
    }
}
