using DSAExperimentation.Relations.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths;

// Held to the cube of relaxations over every middle vertex, written out here, with weights below zero and above.
public sealed class ReweightedDistancesTests
{
    private const int Seed = 20261225;
    private const int Trials = 1_000;

    [Fact]
    public void TryCompute_RandomGraphs_GivesTheDistancesOrFindsTheNegativeCycle()
    {
        var random = new Random(Seed);
        var (cyclic, withNegativeWeight) = (0, 0);

        for (var trial = 0; trial < Trials; trial++)
        {
            var count = random.Next(1, 8);
            var edges = Enumerable.Range(0, random.Next(0, 14))
                .Select(_ => (random.Next(count), random.Next(count), Weight: random.Next(-3, 10)))
                .ToArray();
            var expected = Distances(count, edges);
            var isCyclic = Enumerable.Range(0, count).Any(vertex => expected[vertex, vertex] < 0);

            Assert.Equal(!isCyclic, ReweightedDistances.TryCompute(count, edges, out var distances));
            cyclic += isCyclic ? 1 : 0;

            if (!isCyclic)
            {
                Assert.Equal(expected, distances);
                withNegativeWeight += edges.Any(edge => edge.Weight < 0) ? 1 : 0;
            }
        }

        Assert.InRange(cyclic, Trials / 20, Trials);
        Assert.InRange(withNegativeWeight, Trials / 20, Trials);
    }

    private static int?[,] Distances(int count, (int From, int To, int Weight)[] edges)
    {
        var distances = new int?[count, count];

        for (var vertex = 0; vertex < count; vertex++)
        {
            distances[vertex, vertex] = 0;
        }

        foreach (var (from, to, weight) in edges)
        {
            distances[from, to] = Math.Min(distances[from, to] ?? int.MaxValue, weight);
        }

        for (var middle = 0; middle < count; middle++)
        {
            for (var from = 0; from < count; from++)
            {
                for (var to = 0; to < count; to++)
                {
                    if (distances[from, middle] + distances[middle, to] is { } through)
                    {
                        distances[from, to] = Math.Min(distances[from, to] ?? int.MaxValue, through);
                    }
                }
            }
        }

        return distances;
    }
}
