using DSAExperimentation.Relations.Graphs.Metrics;

namespace DSAExperimentation.Tests.Relations.Graphs.Metrics;

// Held to the definition, with every simple path listed: of the shortest paths between two others, the share that passes
// through a vertex.
public sealed class CentralityTests
{
    private const int Seed = 20261225;
    private const int Trials = 150;
    private const int Decimals = 9;

    [Fact]
    public void Betweenness_RandomGraphs_IsTheShareOfShortestPathsThroughEachVertex()
    {
        var random = new Random(Seed);
        var shared = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var count = random.Next(2, 7);
            var edges = (from first in Enumerable.Range(0, count)
                         from second in Enumerable.Range(first + 1, count - first - 1)
                         where random.Next(2) == 0
                         select (first, second)).ToArray();
            var expected = new double[count];

            for (var from = 0; from < count; from++)
            {
                for (var to = from + 1; to < count; to++)
                {
                    var paths = ShortestPaths(count, edges, from, to);
                    shared += paths.Count > 1 ? 1 : 0;

                    foreach (var inner in paths.SelectMany(path => path[1..^1]))
                    {
                        expected[inner] += 1.0 / paths.Count;
                    }
                }
            }

            var betweenness = Centrality.Betweenness(count, edges);
            Assert.All(Enumerable.Range(0, count), vertex => Assert.Equal(expected[vertex], betweenness[vertex], Decimals));
        }

        Assert.InRange(shared, Trials / 2, int.MaxValue);
    }

    private static List<int[]> ShortestPaths(int count, (int First, int Second)[] edges, int from, int to)
    {
        var all = new List<int[]>();
        Extend([from]);
        return [.. all.Where(path => path.Length == all.Min(other => other.Length))];

        void Extend(int[] path)
        {
            if (path[^1] == to)
            {
                all.Add(path);
                return;
            }

            foreach (var next in Enumerable.Range(0, count).Except(path).Where(next => edges.Contains((path[^1], next)) || edges.Contains((next, path[^1]))))
            {
                Extend([.. path, next]);
            }
        }
    }
}
