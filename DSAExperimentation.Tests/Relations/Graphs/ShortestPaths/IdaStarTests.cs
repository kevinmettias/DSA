using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Tests.Relations.Graphs.ShortestPaths.Fixtures;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths;

public sealed class IdaStarTests
{
    [Fact]
    public void Between_ReportsAnUnreachableTargetBesideACycle() =>
        Assert.Null(Between(new(3, [(0, 1, 1), (1, 0, 1)]), [0, 0, 0]));

    [Fact]
    public void Between_PassesACycleOfZeroWeight() =>
        Assert.Equal([0, 1, 2], Between(new(3, [(0, 1, 0), (1, 0, 0), (1, 2, 3)]), [0, 0, 0])?.Path);

    // A heuristic may say that a vertex is a dead end by estimating int.MaxValue.
    [Fact]
    public void Between_TakesAnInfiniteEstimateForADeadEnd() =>
        Assert.Equal(7, Between(new(4, [(0, 1, 1), (0, 2, 3), (2, 3, 4)]), [0, int.MaxValue, 0, 0])?.Length);

    [Fact]
    public void Between_NegativeWeight_IsRefused() =>
        Assert.Throws<ArgumentException>(() => Between(new(2, [(0, 1, -1)]), [0, 0]));

    // Random graphs with cycles and zero weights, against relaxing every edge until nothing changes, with no
    // heuristic and with half the true remaining distance.
    [Fact]
    public void Between_MatchesRelaxationOnRandomGraphs()
    {
        var random = new Random(20261223);

        for (var round = 0; round < 300; round++)
        {
            var graph = SmallWeightedGraph.Random(random, mostVertices: 6);
            var remaining = graph.DistancesTo(graph.VertexCount - 1);

            foreach (var estimate in new int[][] { new int[graph.VertexCount], [.. remaining.Select(distance => distance / 2 ?? int.MaxValue)] })
            {
                var way = Between(graph, estimate);
                Assert.Equal(remaining[0], way?.Length);

                if (way is { } found)
                {
                    Assert.Equal(found.Length, graph.LengthOf(found.Path));
                }
            }
        }
    }

    // An exact estimate leads straight to the target, along as many edges as there are vertices.
    [Fact]
    public void Between_AlongAPathThroughEveryVertex_IsItsLength()
    {
        const int Last = 100_000;
        var graph = new SmallWeightedGraph(Last + 1, [.. Enumerable.Range(0, Last).Select(from => (from, from + 1, 2))]);

        Assert.Equal(2 * Last, Between(graph, [.. Enumerable.Range(0, Last + 1).Select(vertex => 2 * (Last - vertex))])?.Length);
    }

    // From the first vertex to the last.
    private static (int Length, IReadOnlyList<int> Path)? Between(SmallWeightedGraph graph, int[] estimate) =>
        IdaStar.Between<CompressedWeightedSuccessors<int>, int, CompressedWeightedEdges<int>, int, WithEstimate>(
            graph.Forward, 0, graph.VertexCount - 1, new(estimate));

    private readonly struct WithEstimate(int[] estimate) : ISearchKey<int, int, int>
    {
        public int KeyOf(int vertex, int value) => value + estimate[vertex];
    }
}
