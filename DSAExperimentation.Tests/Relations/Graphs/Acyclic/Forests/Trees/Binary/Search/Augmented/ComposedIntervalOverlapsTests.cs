using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The interval tree from parts. The interval-overlap contract suite holds its answers; what is held here is that it is
// the dedicated tree - the same intervals in the same places after every add - and that each part does its share.
public sealed partial class ComposedIntervalOverlapsTests
{
    private const int Seed = 311;
    private const int Adds = 400;
    private const int Universe = 90;
    private const int LongestInterval = 12;

    [Fact]
    public void Add_UnderPriorityBalance_BuildsTheDedicatedTreesShape()
    {
        var composed = new ComposedIntervalOverlaps<PriorityBalance>(new(new Random(Seed)));
        var dedicated = new IntervalSearchTree<int>(new Random(Seed));

        foreach (var (start, end) in Script())
        {
            composed.Add(start, end);
            dedicated.Insert(start, end, dedicated.Count);

            Assert.Equal(dedicated.Shape(), ShapeOf(composed.Root));
        }
    }

    [Fact]
    public void Add_TheSameIntervalTwice_KeepsBoth()
    {
        var intervals = new ComposedIntervalOverlaps<HeightBalance>(default);
        intervals.Add(3, 5);
        intervals.Add(3, 5);

        Assert.Equal(2, intervals.Count);
    }

    // The question descends once. A long interval that starts early is the case a tree without the summary gets wrong.
    [Fact]
    public void HasOverlap_OnlyTheEarliestIntervalReachesTheQuestion_IsTrue()
    {
        var intervals = new ComposedIntervalOverlaps<HeightBalance>(default);
        intervals.Add(0, 100);

        for (var start = 1; start < 60; start++)
        {
            intervals.Add(start, start);
        }

        Assert.True(intervals.HasOverlap(80, 90));
    }

    [Fact]
    public void Add_ReversedInterval_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ComposedIntervalOverlaps<NoBalance>(default).Add(5, 4));

    [Fact]
    public void HasOverlap_ReversedInterval_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ComposedIntervalOverlaps<NoBalance>(default).HasOverlap(5, 4));

    // Intervals in a small universe, so that equal starts and equal intervals both occur.
    private static IEnumerable<(int Start, int End)> Script()
    {
        var random = new Random(Seed + 1);

        for (var add = 0; add < Adds; add++)
        {
            var start = random.Next(Universe);
            yield return (start, start + random.Next(LongestInterval));
        }
    }

    // The tree written out as the dedicated tree writes itself: each interval, its arrival and the largest end below it.
    private static string ShapeOf(SearchTreeNode<KeptInterval, int>? node) => node is null
        ? "."
        : $"({ShapeOf(node.Left)} {node.Value.Start}-{node.Value.End}#{node.Value.Arrival}^{node.Summary} {ShapeOf(node.Right)})";
}
