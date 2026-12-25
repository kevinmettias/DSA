using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Connectivity;
using DSAExperimentation.Relations.Graphs.Reducing;

namespace DSAExperimentation.Tests.Relations.Graphs.Connectivity;

// Components found by uniting edges against components found by walking them, over every disjoint sets the library
// has. The walk needs each edge from both ends; the unions are given it from one.
public sealed partial class EdgeUnionsTests
{
    private const int Seed = 2026;
    private const int GraphCount = 40;
    private const int MostVertices = 30;

    private static readonly Dictionary<string, Func<int, IDisjointSets>> Sets = new()
    {
        ["disjoint set"] = count => new DisjointSet(count),
        ["quick find"] = count => new QuickFind(count),
        ["signed sizes"] = count => new SignedSizeForest(count),
        ["reachability"] = count => new ReachabilityPartition(count),
    };

    public static TheoryData<string> SetNames => [.. Sets.Keys];

    [Theory]
    [MemberData(nameof(SetNames))]
    public void Of_EdgesFromOneEnd_CountsTheComponentsAWalkFinds(string name)
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var count = random.Next(1, MostVertices);
            var edges = RandomEdges(random, count);
            var vertices = new DenseRangeVertices(count);
            (int From, int To)[] bothEnds = [.. edges, .. edges.Select(edge => (edge.To, edge.From))];

            var sets = EdgeUnions.Of<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren, IDisjointSets>(
                CompressedSuccessors.Of(count, edges), vertices, Sets[name](count));
            var walked = ConnectedComponents.CountDense<
                CompressedSuccessors, DenseRangeVertices, int, OffsetChildren, BreadthFirstReduceOrder<int>>(
                CompressedSuccessors.Of(count, bothEnds), vertices);

            Assert.Equal(walked, PartitionReadings.SetCount(sets));
        }
    }

    [Fact]
    public void Of_ItsOwnSets_ConnectsWhatAPathJoinsAndNothingElse()
    {
        var sets = EdgeUnions.Of<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren>(
            CompressedSuccessors.Of(5, [(1, 0), (1, 2), (4, 3)]), new DenseRangeVertices(5));

        Assert.True(sets.IsConnected(0, 2));
        Assert.True(sets.IsConnected(3, 4));
        Assert.False(sets.IsConnected(2, 3));
    }

    // What the sets already hold is an edge set too, so one graph's components can be added to another's.
    [Fact]
    public void Of_SetsAlreadyUnited_KeepsTheirUnions()
    {
        var sets = new QuickFind(4);
        sets.Union(0, 1);

        EdgeUnions.Of<CompressedSuccessors, DenseRangeVertices, int, OffsetChildren, QuickFind>(
            CompressedSuccessors.Of(4, [(1, 2)]), new DenseRangeVertices(4), sets);

        Assert.True(sets.IsConnected(0, 2));
        Assert.Equal(2, PartitionReadings.SetCount(sets));
    }

    private static (int From, int To)[] RandomEdges(Random random, int count) =>
        [.. Enumerable.Range(0, random.Next(count + 1)).Select(_ => (random.Next(count), random.Next(count)))];
}
