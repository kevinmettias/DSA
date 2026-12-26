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

    // The ranks are what a visitor's chances settle at, with the chance of each move written out as a table.
    [Fact]
    public void PageRank_RandomGraphsWithDeadEnds_IsLeftAloneByTheWalk()
    {
        const double Damping = 0.8;
        var random = new Random(Seed);
        var deadEnds = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var count = random.Next(1, 8);
            var edges = Enumerable.Range(0, random.Next(12)).Select(_ => (From: random.Next(count), To: random.Next(count))).ToArray();
            var ranks = Centrality.PageRank(count, edges, Damping, 200);

            for (var to = 0; to < count; to++)
            {
                Assert.Equal(Enumerable.Range(0, count).Sum(from => ranks[from] * Chance(from, to)), ranks[to], Decimals);
            }

            Assert.Equal(1.0, ranks.Sum(), Decimals);
            deadEnds += Enumerable.Range(0, count).Count(vertex => edges.All(edge => edge.From != vertex));

            double Chance(int from, int to)
            {
                var leaving = edges.Where(edge => edge.From == from).ToArray();
                var following = leaving.Length == 0 ? 1.0 / count : leaving.Count(edge => edge.To == to) / (double)leaving.Length;
                return (Damping * following) + ((1.0 - Damping) / count);
            }
        }

        Assert.True(deadEnds > Trials / 2);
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
