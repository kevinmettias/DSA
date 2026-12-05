using DSAExperimentation.Algorithms.ShortestPaths;
using DSAExperimentation.DataStructures.Deque;
using DSAExperimentation.Tests.Algorithms.ShortestPaths.Fixtures;

using Edges = DSAExperimentation.DataStructures.Graph.Contracts.Ordering.ListEdges<
    DSAExperimentation.Tests.Algorithms.ShortestPaths.Fixtures.WeightedNode, int>;
using Entry = (DSAExperimentation.Tests.Algorithms.ShortestPaths.Fixtures.WeightedNode Vertex, int Distance);
using Weighted = DSAExperimentation.DataStructures.Graph.Contracts.Topologies.StaticWeightedSuccessors<
    DSAExperimentation.Tests.Algorithms.ShortestPaths.Fixtures.WeightedTopology,
    DSAExperimentation.Tests.Algorithms.ShortestPaths.Fixtures.WeightedNode,
    DSAExperimentation.DataStructures.Graph.Contracts.Ordering.ListEdges<
        DSAExperimentation.Tests.Algorithms.ShortestPaths.Fixtures.WeightedNode, int>,
    int>;

namespace DSAExperimentation.Tests.Algorithms.ShortestPaths;

// 0-1 BFS is Dijkstra under a weight alphabet that makes a deque sufficient, so Dijkstra is its
// reference: on random graphs of 0- and 1-weighted edges, with parallel edges and cycles, every deque
// witness must give Dijkstra's distances and leave the frontier drained.
public sealed class ZeroOneBreadthFirstDistancesTests
{
    private const int VertexCount = 80;
    private const int EdgeCount = 500;
    private const int GraphCount = 5;
    private const int Seed = 2026;
    private const int HeavierThanUnit = 2;

    [Fact]
    public void From_EveryDequeWitness_GivesDijkstrasDistances()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var source = RandomZeroOneGraph(random);
            var expected = ShortestPath.Dijkstra<Weighted, WeightedNode, Edges, int>(default, source);

            AssertSame(expected, ZeroOneBreadthFirstDistances.From<Weighted, WeightedNode, Edges>(default, source));
            AssertAgrees(expected, source, new Deque<Entry>());
            AssertAgrees(expected, source, new LinkedDeque<Entry>());
        }
    }

    [Fact]
    public void From_DrainsTheFrontierInNondecreasingDistance()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var source = RandomZeroOneGraph(random);
            var frontier = new RecordingDeque<Entry>();

            _ = ZeroOneBreadthFirstDistances.From<Weighted, WeightedNode, Edges, RecordingDeque<Entry>>(
                default, source, frontier);

            var drained = frontier.PoppedFromFront.Select(entry => entry.Distance).ToArray();
            Assert.Equal(drained.Order(), drained);
        }
    }

    [Fact]
    public void From_FreeEdgeAfterUnitEdge_SettlesAtTheCheaperDistance()
    {
        // s -1-> a -0-> t and s -1-> t: both reach t at 1, and a free edge never adds distance.
        var s = new WeightedNode("s");
        var a = new WeightedNode("a");
        var t = new WeightedNode("t");
        s.Edges.Add((1, a));
        s.Edges.Add((1, t));
        a.Edges.Add((0, t));

        var distances = ZeroOneBreadthFirstDistances.From<Weighted, WeightedNode, Edges>(default, s);

        Assert.Equal(1, distances[a]);
        Assert.Equal(1, distances[t]);
    }

    [Fact]
    public void From_EdgeHeavierThanOne_Throws()
    {
        var s = new WeightedNode("s");
        s.Edges.Add((HeavierThanUnit, new WeightedNode("t")));

        Assert.Throws<InvalidOperationException>(
            () => ZeroOneBreadthFirstDistances.From<Weighted, WeightedNode, Edges>(default, s));
    }

    [Fact]
    public void From_FrontierAlreadyHoldingEntries_Throws()
    {
        var s = new WeightedNode("s");
        var frontier = new Deque<Entry>();
        frontier.PushBack((s, 0));

        Assert.Throws<ArgumentException>(
            () => ZeroOneBreadthFirstDistances.From<Weighted, WeightedNode, Edges, Deque<Entry>>(default, s, frontier));
    }

    private static void AssertAgrees<TDeque>(Dictionary<WeightedNode, int> expected, WeightedNode source, TDeque frontier)
        where TDeque : class, IDeque<Entry>
    {
        AssertSame(expected, ZeroOneBreadthFirstDistances.From<Weighted, WeightedNode, Edges, TDeque>(default, source, frontier));
        Assert.Equal(0, frontier.Count);
    }

    private static void AssertSame(Dictionary<WeightedNode, int> expected, Dictionary<WeightedNode, int> actual)
        => Assert.Equal(expected.OrderBy(pair => pair.Key.Name), actual.OrderBy(pair => pair.Key.Name));

    private static WeightedNode RandomZeroOneGraph(Random random)
    {
        var nodes = Enumerable.Range(0, VertexCount).Select(index => new WeightedNode($"v{index}")).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            var from = nodes[random.Next(VertexCount)];
            var to = nodes[random.Next(VertexCount)];
            from.Edges.Add((random.Next(HeavierThanUnit), to));
        }

        return nodes[0];
    }
}
