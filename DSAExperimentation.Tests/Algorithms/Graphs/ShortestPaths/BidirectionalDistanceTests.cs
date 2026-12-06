using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// Bidirectional search against a plain forward breadth-first search on random directed graphs: for every
// sampled pair - the same vertex, near and far pairs, unreachable targets - the meeting-in-the-middle
// distance must be the one-ended distance. The reverse adjacency is built from the forward one, so it
// keeps IPredecessors' law by construction.
public sealed class BidirectionalDistanceTests
{
    private const int VertexCount = 60;
    private const int GraphCount = 30;
    private const int PairsPerGraph = 40;
    private const int EdgePercent = 4;
    private const int Percent = 100;
    private const int Seed = 2026;

    [Fact]
    public void Between_RandomDirectedGraphs_MatchesAOneEndedSearch()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var forward = Enumerable.Range(0, VertexCount).Select(_ => Enumerable.Range(0, VertexCount).Where(_ => random.Next(Percent) < EdgePercent).ToList()).ToArray();
            var backward = Enumerable.Range(0, VertexCount).Select(_ => new List<int>()).ToArray();
            for (var from = 0; from < VertexCount; from++)
            {
                forward[from].ForEach(to => backward[to].Add(from));
            }

            for (var pair = 0; pair < PairsPerGraph; pair++)
            {
                var (source, target) = (random.Next(VertexCount), random.Next(VertexCount));

                Assert.Equal(
                    OneEnded(forward, source, target),
                    BidirectionalDistance.Between<ForwardGraph, ReverseGraph, int, ListChildren<int>, ListChildren<int>>(
                        new ForwardGraph(forward), new ReverseGraph(backward), source, target));
            }
        }
    }

    private static int? OneEnded(List<int>[] adjacency, int source, int target)
    {
        var distance = new Dictionary<int, int> { [source] = 0 };
        var pending = new Queue<int>([source]);

        while (pending.TryDequeue(out var vertex))
        {
            if (vertex == target)
            {
                return distance[vertex];
            }

            foreach (var next in adjacency[vertex].Where(next => distance.TryAdd(next, distance[vertex] + 1)))
            {
                pending.Enqueue(next);
            }
        }

        return null;
    }

    private readonly struct ForwardGraph(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }

    private readonly struct ReverseGraph(List<int>[] reverse) : IPredecessors<int, ListChildren<int>>
    {
        public ListChildren<int> Predecessors(int vertex) => new(reverse[vertex]);
    }
}
