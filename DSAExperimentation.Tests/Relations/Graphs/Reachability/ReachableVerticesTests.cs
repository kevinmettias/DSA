using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Reachability;

namespace DSAExperimentation.Tests.Relations.Graphs.Reachability;

// Held to the steps that relaxing every edge until nothing changes gives.
public sealed class ReachableVerticesTests
{
    private const int Seed = 20261225;
    private const int Trials = 500;

    [Fact]
    public void From_RandomGraphs_FindsWhatRelaxationFinds()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < Trials; trial++)
        {
            var count = random.Next(1, 9);
            var edges = Enumerable.Range(0, random.Next(0, 16)).Select(_ => (From: random.Next(count), To: random.Next(count))).ToArray();
            int[] starts = [.. Enumerable.Range(0, random.Next(1, 3)).Select(_ => random.Next(count))];
            var expected = Steps(count, edges, starts);

            var reached = ReachableVertices<int>.From(starts, from => edges.Where(edge => edge.From == from).Select(edge => edge.To));

            Assert.Equal(expected, Enumerable.Range(0, count).Select(reached.StepsTo));
            Assert.Equal(expected.Count(steps => steps is not null), reached.Count);
            Assert.Equal(reached.InOrder.Select(reached.StepsTo).Order(), reached.InOrder.Select(reached.StepsTo));
            Assert.All(Enumerable.Range(0, count), vertex => AssertPath(reached.PathTo(vertex), edges, starts, vertex, expected[vertex]));
        }
    }

    [Fact]
    public void TryFind_StopsAtANearestVertexWithTheProperty()
    {
        var asked = new List<int>();

        Assert.True(ReachableVertices<int>.TryFind([1], Next, vertex => vertex >= 4, out var path));
        Assert.Equal([1, 2, 4], path);
        Assert.Equal([1, 2, 3], asked);
        Assert.False(ReachableVertices<int>.TryFind([1], vertex => Next(vertex).Where(next => next < 20), vertex => vertex > 20, out _));
        Assert.False(ReachableVertices<int>.TryFind([], Next, _ => true, out _));

        IEnumerable<int> Next(int vertex)
        {
            asked.Add(vertex);
            return vertex < 100 ? [2 * vertex, (2 * vertex) + 1] : [];
        }
    }

    [Fact]
    public void From_AComparerOfWhatArraysHold_MeetsEachArrayOnce()
    {
        var orders = ReachableVertices<int[]>.From([[0, 1, 2]], Swapped, SequenceEquality<int>.Instance);

        Assert.Equal(6, orders.Count);
        Assert.Equal(3, orders.StepsTo([2, 1, 0]));
        Assert.Equal([[0, 1, 2], [1, 0, 2], [1, 2, 0]], orders.PathTo([1, 2, 0]));
        Assert.False(orders.Contains([0, 0, 0]));
        Assert.Empty(orders.PathTo([0, 0, 0]));

        static IEnumerable<int[]> Swapped(int[] order) => [[order[1], order[0], order[2]], [order[0], order[2], order[1]]];
    }

    private static void AssertPath(IReadOnlyList<int> path, (int From, int To)[] edges, int[] starts, int vertex, int? steps)
    {
        Assert.Equal(steps + 1 ?? 0, path.Count);

        if (path.Count > 0)
        {
            Assert.Contains(path[0], starts);
            Assert.Equal(vertex, path[^1]);
            Assert.All(path.Zip(path.Skip(1)), step => Assert.Contains(step, edges));
        }
    }

    private static int?[] Steps(int count, (int From, int To)[] edges, int[] starts)
    {
        var steps = new int?[count];

        foreach (var start in starts)
        {
            steps[start] = 0;
        }

        for (var round = 0; round < count; round++)
        {
            foreach (var (from, to) in edges)
            {
                if (steps[from] is { } known && !(steps[to] <= known + 1))
                {
                    steps[to] = known + 1;
                }
            }
        }

        return steps;
    }
}
