using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Sequences.Deques;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures;

using Edges = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode, int>;
using IntEdges = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<int, int>;
using Entry = (DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode Vertex, int Distance);
using Weighted = DSAExperimentation.DataStructures.Graphs.Contracts.Topologies.StaticWeightedSuccessors<
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedTopology,
    DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode,
    DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<
        DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths.Fixtures.WeightedNode, int>,
    int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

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

    // Integer vertices over a dense universe: the distances fill a DenseVertexMap, one array slot per
    // vertex, and must answer exactly as the dictionary overload does - including leaving a vertex the
    // source cannot reach unset rather than at the default zero.
    [Fact]
    public void From_IntoADenseMap_AnswersAsTheDictionaryOverload()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomIntZeroOneGraph(random);
            var expected = ZeroOneBreadthFirstDistances.From<IntGraph, int, IntEdges>(adjacency, 0);
            var distances = new DenseVertexMap<int, int, ArrayVertices<int>>(universe);

            ZeroOneBreadthFirstDistances.From<IntGraph, int, IntEdges, Deque<(int Vertex, int Distance)>, DenseVertexMap<int, int, ArrayVertices<int>>>(
                adjacency, 0, new Deque<(int Vertex, int Distance)>(), distances);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(expected.TryGetValue(vertex, out var want), distances.TryGetValue(vertex, out var got));
                Assert.Equal(want, got);
            }
        }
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

    // Sparse enough (one edge per vertex on average) that some vertices stay unreached.
    private static IntGraph RandomIntZeroOneGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < VertexCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(HeavierThanUnit), random.Next(VertexCount)));
        }

        return new IntGraph(adjacency);
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }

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
