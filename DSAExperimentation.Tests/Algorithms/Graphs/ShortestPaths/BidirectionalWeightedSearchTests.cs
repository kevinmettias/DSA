using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// Both searches against the distances every edge relaxed to a fixed point gives, under heuristics that are admissible
// and mostly not consistent.
public sealed partial class BidirectionalWeightedSearchTests
{
    private const int Seed = 20261223;

    [Fact]
    public void AStar_TheHeuristicsKeysMeetBeforeTheShorterPathIsFound_StillReturnsTheShorterPath()
    {
        int[] heuristic = [3, 2, 0];

        Assert.Equal(3, BidirectionalWeightedSearch.AStar(3, [(0, 1, 1), (0, 2, 5), (1, 2, 2)], 0, 2, vertex => heuristic[vertex]));
    }

    [Fact]
    public void AStar_RandomGraphsAndAdmissibleHeuristics_ReturnsTheRelaxedDistance()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 2_000; round++)
        {
            var (vertexCount, edges) = RandomGraph(random);
            var toTarget = DistancesTo(vertexCount, edges, target: vertexCount - 1);
            var heuristic = toTarget.Select(distance => random.Next(0, Math.Min(distance, 40) + 1)).ToArray();

            Assert.Equal(
                toTarget[0],
                BidirectionalWeightedSearch.AStar(vertexCount, edges, 0, vertexCount - 1, vertex => heuristic[vertex]));
        }
    }

    [Fact]
    public void Dijkstra_RandomGraphs_ReturnsTheRelaxedDistance()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 2_000; round++)
        {
            var (vertexCount, edges) = RandomGraph(random);

            Assert.Equal(
                DistancesTo(vertexCount, edges, target: vertexCount - 1)[0],
                BidirectionalWeightedSearch.Dijkstra(vertexCount, edges, 0, vertexCount - 1));
        }
    }

    private static (int VertexCount, (int From, int To, int Weight)[] Edges) RandomGraph(Random random)
    {
        var vertexCount = random.Next(2, 9);
        var edges = Enumerable.Range(0, random.Next(1, 20))
            .Select(_ => (random.Next(vertexCount), random.Next(vertexCount), random.Next(0, 10)))
            .ToArray();
        return (vertexCount, edges);
    }

    private static int[] DistancesTo(int vertexCount, (int From, int To, int Weight)[] edges, int target)
    {
        var distances = Enumerable.Repeat(int.MaxValue, vertexCount).ToArray();
        distances[target] = 0;
        for (var pass = 0; pass < vertexCount; pass++)
        {
            foreach (var (from, to, weight) in edges)
            {
                if (distances[to] != int.MaxValue)
                {
                    distances[from] = Math.Min(distances[from], distances[to] + weight);
                }
            }
        }

        return distances;
    }
}
