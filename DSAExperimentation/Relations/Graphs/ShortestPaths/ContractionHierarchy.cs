using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.ShortestPaths;

// The vertices are taken out one at a time, and each is higher than those taken out before it. Where a shortest path went
// through the one taken out, an edge past it keeps the distance, a shortcut. So every shortest path has a counterpart that
// climbs and then descends. A question is answered by climbing from both ends, and the distance is the least sum at a vertex
// both climbs reach. The climbs are short when the heights are spread well, so the next vertex out is one that needs few
// shortcuts for the edges it takes along, and one whose neighbours are still there.
//
// A shortcut is left out when another way past the vertex is as short. The answers would be the same with it.
/// <summary>A graph prepared once so that the distance between any two vertices is found by two short climbs.</summary>
public sealed class ContractionHierarchy
{
    private const string NegativeWeightMessage = "Every weight must be zero or more.";

    private readonly CompressedWeightedSuccessors<int> _up;
    private readonly CompressedWeightedSuccessors<int> _upAgainstTheEdges;

    /// <summary>Prepares a graph.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Directed edges, none with a negative weight.</param>
    /// <exception cref="ArgumentException">A weight is negative.</exception>
    public ContractionHierarchy(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);

        if (edges.Any(edge => edge.Weight < 0))
        {
            throw new ArgumentException(NegativeWeightMessage, nameof(edges));
        }

        var left = new RemainingEdges(vertexCount);

        foreach (var (from, to, weight) in edges)
        {
            left.Shorten(from, to, weight);
        }

        List<(int From, int To, int Weight)> climbing = [];
        List<(int From, int To, int Weight)> descending = [];
        var neighboursGone = new int[vertexCount];
        var next = new IndexedHeap<(int Cost, int Vertex), MinHeapOrder<(int Cost, int Vertex)>>(vertexCount);

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            next.Push(vertex, (left.CostOf(vertex), vertex));
        }

        while (next.TryPop(out var lowest, out _))
        {
            var (into, outOf) = left.TakeOut(lowest);
            climbing.AddRange(outOf.Select(edge => (lowest, edge.Key, edge.Value)));
            descending.AddRange(into.Select(edge => (lowest, edge.Key, edge.Value)));
            ShortcutCount += left.KeepDistancesPast(into, outOf);

            foreach (var neighbour in into.Keys.Union(outOf.Keys))
            {
                neighboursGone[neighbour]++;
                next.Update(neighbour, (left.CostOf(neighbour) + neighboursGone[neighbour], neighbour));
            }
        }

        _up = new(new(vertexCount, climbing));
        _upAgainstTheEdges = new(new(vertexCount, descending));
    }

    /// <summary>The number of edges added, or made lighter, to keep a distance.</summary>
    public int ShortcutCount { get; }

    /// <summary>The distance between two vertices.</summary>
    /// <param name="source">Where the path starts.</param>
    /// <param name="target">Where the path ends.</param>
    /// <returns>The distance, or null when there is no path.</returns>
    public int? Distance(int source, int target)
    {
        var fromSource = Climb(_up, source);
        var fromTarget = Climb(_upAgainstTheEdges, target);
        int? least = null;

        foreach (var (top, distance) in fromSource)
        {
            if (fromTarget.TryGetValue(top, out var rest) && !(least <= distance + rest))
            {
                least = distance + rest;
            }
        }

        return least;
    }

    /// <summary>How many vertices the two climbs of a question meet.</summary>
    /// <param name="source">Where the path starts.</param>
    /// <param name="target">Where the path ends.</param>
    /// <returns>The vertices met, one met by both counted twice.</returns>
    public int VerticesMet(int source, int target) => Climb(_up, source).Count + Climb(_upAgainstTheEdges, target).Count;

    private static Dictionary<int, int> Climb(CompressedWeightedSuccessors<int> up, int from) =>
        ShortestPath.Dijkstra<CompressedWeightedSuccessors<int>, int, CompressedWeightedEdges<int>, int>(up, from);

    // The graph between the vertices not yet taken out, with the lightest edge between any two, readable from both ends.
    private sealed class RemainingEdges(int vertexCount)
    {
        private readonly Dictionary<int, int>[] _outOf = [.. Enumerable.Range(0, vertexCount).Select(_ => new Dictionary<int, int>())];
        private readonly Dictionary<int, int>[] _into = [.. Enumerable.Range(0, vertexCount).Select(_ => new Dictionary<int, int>())];

        public void Shorten(int from, int to, int weight)
        {
            if (from != to && !(_outOf[from].TryGetValue(to, out var known) && known <= weight))
            {
                _outOf[from][to] = _into[to][from] = weight;
            }
        }

        // The most shortcuts that taking a vertex out could need, less the edges that go with it.
        public int CostOf(int vertex) =>
            (_into[vertex].Count * _outOf[vertex].Count) - _into[vertex].Keys.Count(_outOf[vertex].ContainsKey) - _into[vertex].Count - _outOf[vertex].Count;

        public (Dictionary<int, int> Into, Dictionary<int, int> OutOf) TakeOut(int vertex)
        {
            foreach (var from in _into[vertex].Keys)
            {
                _outOf[from].Remove(vertex);
            }

            foreach (var to in _outOf[vertex].Keys)
            {
                _into[to].Remove(vertex);
            }

            return (_into[vertex], _outOf[vertex]);
        }

        public int KeepDistancesPast(Dictionary<int, int> into, Dictionary<int, int> outOf)
        {
            var shortcuts = 0;

            foreach (var (from, first) in into)
            {
                var past = DistancesUpTo(first + outOf.Values.DefaultIfEmpty().Max(), from);

                foreach (var (to, second) in outOf)
                {
                    if (to != from && !(past.TryGetValue(to, out var other) && other <= first + second))
                    {
                        Shorten(from, to, first + second);
                        shortcuts++;
                    }
                }
            }

            return shortcuts;
        }

        private Dictionary<int, int> DistancesUpTo(int limit, int from)
        {
            var distances = new HashVertexMap<int, int>();
            var within = new Within(limit);
            var open = new HeapedVertices<
                int, int, int, Within, LesserNumber<int>, Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
                HashVertexMap<int, int>, HashVertexSet<int>>(new(), within, distances, new());
            open.Offer(from, 0);

            GraphSearch.Run<
                int, ListEdges<int, int>, int, int, Outward, WeightSum<int>,
                HeapedVertices<
                    int, int, int, Within, LesserNumber<int>, Heap<(int Node, int Priority), ByPriorityOrder<int, int>>,
                    HashVertexMap<int, int>, HashVertexSet<int>>,
                Within, DiscardingVertexSink<int, int>>(new(_outOf), default, ref open, ref within, default);

            return distances.Values;
        }
    }

    private readonly struct Outward(Dictionary<int, int>[] outOf) : IWeightedSuccessors<int, ListEdges<int, int>, int>
    {
        public ListEdges<int, int> Successors(int vertex) => new([.. outOf[vertex].Select(edge => (edge.Value, edge.Key))]);
    }

    // Ends the search at the first vertex farther away than any shortcut would be long.
    private readonly struct Within(int limit) : ISearchKey<int, int, int>, ISearchVisitor<int, int>
    {
        public int KeyOf(int vertex, int value) => value;

        public bool Visit(int vertex, int value) => value <= limit;
    }
}
