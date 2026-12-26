using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using Queues = DSAExperimentation.Products.Sequences.Deques.Queues;

namespace DSAExperimentation.Tests.Relations.Graphs.Searching;

public sealed class GraphSearchTests
{
    // 0 -> 1 -> 2 -> 3, and 4 -> 2 beside it.
    private static readonly CompressedWeightedSuccessors<int> Graph = new(new(5, [(0, 1, 1), (1, 2, 1), (2, 3, 1), (4, 2, 1)]));

    [Fact]
    public void Run_TheVisitorEndsIt_GoesNoFartherThanThatVertex()
    {
        var steps = new HashVertexMap<int, int>();
        var open = new QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>(new(), steps);
        var until = new Taken([], EndAt: 1);
        open.Offer(0, 0);

        Run(ref open, ref until, default(DiscardingVertexSink<int, int>));

        Assert.Equal([0, 1], until.Vertices);
        Assert.False(steps.TryGetValue(2, out _));
    }

    [Fact]
    public void Run_SeveralStarts_EachBeginsAtItsOwnValue()
    {
        var steps = new HashVertexMap<int, int>();
        var before = new HashVertexMap<int, int>();
        var open = new QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>(new(), steps);
        var all = new Taken([], EndAt: null);
        open.Offer(0, 0);
        open.Offer(4, 10);

        Run(ref open, ref all, before);

        Assert.Equal([0, 4, 1, 2, 3], all.Vertices);
        Assert.Equal(new Dictionary<int, int> { [0] = 0, [4] = 10, [1] = 1, [2] = 11, [3] = 12 }, steps.Values);
        Assert.Equal(new Dictionary<int, int> { [1] = 0, [2] = 4, [3] = 2 }, before.Values);
    }

    [Fact]
    public void Run_AgainFromAnotherStart_GoesOnlyWhereTheFirstDidNot()
    {
        var open = new QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>(new(), new());
        var first = new Taken([], EndAt: null);
        var second = new Taken([], EndAt: null);

        open.Offer(1, 0);
        Run(ref open, ref first, default(DiscardingVertexSink<int, int>));
        open.Offer(0, 0);
        Run(ref open, ref second, default(DiscardingVertexSink<int, int>));

        Assert.Equal([1, 2, 3], first.Vertices);
        Assert.Equal([0], second.Vertices);
    }

    [Fact]
    public void Run_AnExtensionThatRefusesAnEdge_DoesNotCrossIt()
    {
        var open = new QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>(new(), new());
        var all = new Taken([], EndAt: null);
        open.Offer(0, 0);

        GraphSearch.Run<
            int, CompressedWeightedEdges<int>, int, int, CompressedWeightedSuccessors<int>, AtMostTwo,
            QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>, Taken, DiscardingVertexSink<int, int>>(
            Graph, default, ref open, ref all, default);

        Assert.Equal([0, 1, 2], all.Vertices);
    }

    // Shortest paths are this search with a heap for the open vertices. Where every edge weighs one, a queue gives the same.
    [Fact]
    public void Run_EveryEdgeWeighsOne_AQueueGivesTheShortestPathsThatAHeapGives()
    {
        var random = new Random(20261225);

        for (var trial = 0; trial < 100; trial++)
        {
            var vertices = random.Next(1, 30);
            var edges = Enumerable.Range(0, random.Next(80)).Select(_ => (random.Next(vertices), random.Next(vertices), 1)).ToArray();
            var graph = new CompressedWeightedSuccessors<int>(new(vertices, edges));
            var steps = new HashVertexMap<int, int>();
            var open = new QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>(new(), steps);
            var all = new Taken([], EndAt: null);
            open.Offer(0, 0);

            GraphSearch.Run<
                int, CompressedWeightedEdges<int>, int, int, CompressedWeightedSuccessors<int>, WeightSum<int>,
                QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>, Taken, DiscardingVertexSink<int, int>>(
                graph, default, ref open, ref all, default);

            Assert.Equal(ShortestPath.Dijkstra<CompressedWeightedSuccessors<int>, int, CompressedWeightedEdges<int>, int>(graph, 0), steps.Values);
        }
    }

    private static void Run<TPredecessors>(
        ref QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>> open, ref Taken visitor, TPredecessors predecessors)
        where TPredecessors : struct, IVertexSink<int, int> =>
        GraphSearch.Run<
            int, CompressedWeightedEdges<int>, int, int, CompressedWeightedSuccessors<int>, WeightSum<int>,
            QueuedVertices<int, int, Queues.Queue<int>, HashVertexMap<int, int>>, Taken, TPredecessors>(
            Graph, default, ref open, ref visitor, predecessors);

    private readonly record struct Taken(List<int> Vertices, int? EndAt) : ISearchVisitor<int, int>
    {
        public bool Visit(int vertex, int value)
        {
            Vertices.Add(vertex);
            return vertex != EndAt;
        }
    }

    private readonly struct AtMostTwo : IWayExtension<int, int>
    {
        public bool TryExtend(int way, int edge, out int longer)
        {
            longer = way + edge;
            return longer <= 2;
        }
    }
}
