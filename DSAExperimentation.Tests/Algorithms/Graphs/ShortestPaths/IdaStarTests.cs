using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

public sealed class IdaStarTests
{
    [Fact]
    public void ShortestDistance_ReportsAnUnreachableTargetBesideACycle() =>
        Assert.Equal(int.MaxValue, IdaStar.ShortestDistance(3, [(0, 1, 1), (1, 0, 1)], 0, 2, _ => 0));

    [Fact]
    public void ShortestDistance_PassesACycleOfZeroWeight() =>
        Assert.Equal(3, IdaStar.ShortestDistance(3, [(0, 1, 0), (1, 0, 0), (1, 2, 3)], 0, 2, _ => 0));

    // A heuristic may say that a vertex is a dead end by estimating int.MaxValue.
    [Fact]
    public void ShortestDistance_TakesAnInfiniteEstimateForADeadEnd() =>
        Assert.Equal(
            7,
            IdaStar.ShortestDistance(
                4, [(0, 1, 1), (0, 2, 3), (2, 3, 4)], 0, 3, vertex => vertex == 1 ? int.MaxValue : 0));

    // Random graphs with cycles and zero weights, against relaxing every edge until nothing changes, with no
    // heuristic and with half the true remaining distance.
    [Fact]
    public void ShortestDistance_MatchesRelaxationOnRandomGraphs()
    {
        var random = new Random(20261223);

        for (var graph = 0; graph < 300; graph++)
        {
            var vertexCount = random.Next(2, 7);
            var edges = Enumerable.Range(0, random.Next(1, 11))
                .Select(_ => (random.Next(vertexCount), random.Next(vertexCount), random.Next(5)))
                .ToArray();
            var remaining = DistancesTo(vertexCount - 1, vertexCount, edges);

            Assert.Equal(remaining[0], IdaStar.ShortestDistance(vertexCount, edges, 0, vertexCount - 1, _ => 0));
            Assert.Equal(
                remaining[0],
                IdaStar.ShortestDistance(
                    vertexCount,
                    edges,
                    0,
                    vertexCount - 1,
                    vertex => remaining[vertex] == int.MaxValue ? int.MaxValue : remaining[vertex] / 2));
        }
    }

    private static int[] DistancesTo(int target, int vertexCount, (int From, int To, int Weight)[] edges)
    {
        var distances = new int[vertexCount];
        Array.Fill(distances, int.MaxValue);
        distances[target] = 0;

        for (var changed = true; changed;)
        {
            changed = false;
            foreach (var (from, to, weight) in edges)
            {
                if (distances[to] != int.MaxValue && distances[to] + weight < distances[from])
                {
                    distances[from] = distances[to] + weight;
                    changed = true;
                }
            }
        }

        return distances;
    }

    // An exact estimate leads straight to the target, along as many edges as there are vertices.
    [Fact]
    public void ShortestDistance_AlongAPathThroughEveryVertex_IsItsLength()
    {
        const int Last = 100_000;
        var edges = Enumerable.Range(0, Last).Select(from => (from, from + 1, 2)).ToArray();

        Assert.Equal(2 * Last, IdaStar.ShortestDistance(Last + 1, edges, 0, Last, vertex => 2 * (Last - vertex)));
    }
}
