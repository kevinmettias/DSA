using DSAExperimentation.Algorithms.Graphs.Matching;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Matching;

public sealed class PerfectMatchingsTests
{
    // The complete graph on 2n vertices has 1, 3, 15, 105, ... matchings: the double factorial of 2n - 1.
    [Fact]
    public void Count_OfTheCompleteGraph_IsTheDoubleFactorial()
    {
        Assert.Equal([1, 1, 3, 15, 105, 945], Enumerable.Range(0, 6).Select(pairs => PerfectMatchings.Count(2 * pairs, Complete(2 * pairs))).ToArray());
        Assert.Equal([0, 0, 0], Enumerable.Range(0, 3).Select(pairs => PerfectMatchings.Count((2 * pairs) + 1, Complete((2 * pairs) + 1))).ToArray());
    }

    // The matchings of a ladder of n rungs are the Fibonacci numbers: a rung is matched across or with the next rung.
    [Fact]
    public void Count_OfALadder_FollowsTheFibonacciNumbers()
    {
        Assert.Equal([1, 2, 3, 5, 8, 13, 21, 34], Enumerable.Range(1, 8).Select(rungs => PerfectMatchings.Count(2 * rungs, Ladder(rungs))).ToArray());
    }

    // Each matching is found exactly once, which a search over all the ways to pair the vertices confirms.
    [Fact]
    public void Count_OfGraphsDrawnAtRandom_IsTheNumberOfPairingsInsideThem()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            var vertices = random.Next(1, 9);
            (int First, int Second)[] edges = [.. Complete(vertices).Where(_ => random.NextDouble() < 0.55)];

            Assert.Equal(ByExhaustion(vertices, edges), PerfectMatchings.Count(vertices, edges));
        }
    }

    // An edge is matched in as many matchings as the graph without its two vertices has.
    [Fact]
    public void EdgeShares_AreTheMatchingsThroughAnEdgeOutOfAllOfThem()
    {
        var random = new Random(20261225);

        for (var round = 0; round < 60; round++)
        {
            var vertices = 2 * random.Next(1, 5);
            (int First, int Second)[] edges = [.. Complete(vertices).Where(_ => random.NextDouble() < 0.7)];
            var all = PerfectMatchings.Count(vertices, edges);
            var shares = PerfectMatchings.EdgeShares(vertices, edges);

            Assert.Equal(edges.Length, shares.Length);
            Assert.All(shares.Zip(edges), pair => Assert.Equal(
                all == 0 ? 0 : (double)Without(vertices, edges, pair.Second) / all, pair.First, 12));
        }

        Assert.All(PerfectMatchings.EdgeShares(3, [(0, 1), (1, 2)]), share => Assert.Equal(0, share));
    }

    // The matchings through an edge are those of the graph with its two vertices left out, renumbered.
    private static long Without(int vertices, IReadOnlyList<(int First, int Second)> edges, (int First, int Second) edge)
    {
        int[] number = [.. Enumerable.Range(0, vertices).Select(vertex => vertex - (vertex > edge.First ? 1 : 0) - (vertex > edge.Second ? 1 : 0))];

        return PerfectMatchings.Count(
            vertices - 2,
            [.. edges.Where(other => !Touches(other, edge)).Select(other => (number[other.First], number[other.Second]))]);
    }

    private static bool Touches((int First, int Second) edge, (int First, int Second) other) =>
        edge.First == other.First || edge.First == other.Second || edge.Second == other.First || edge.Second == other.Second;

    private static (int First, int Second)[] Complete(int vertices) =>
        [.. Enumerable.Range(0, vertices).SelectMany(first => Enumerable.Range(first + 1, vertices - first - 1).Select(second => (first, second)))];

    private static (int First, int Second)[] Ladder(int rungs) =>
        [.. Enumerable.Range(0, rungs).Select(rung => (2 * rung, (2 * rung) + 1)),
         .. Enumerable.Range(0, rungs - 1).SelectMany(rung => new[] { (2 * rung, (2 * rung) + 2), ((2 * rung) + 1, (2 * rung) + 3) })];

    // Every way to pair the vertices, counting those whose pairs are all edges.
    private static long ByExhaustion(int vertices, IReadOnlyList<(int First, int Second)> edges)
    {
        HashSet<(int, int)> present = [.. edges.Select(edge => (Math.Min(edge.First, edge.Second), Math.Max(edge.First, edge.Second)))];

        return Pairings([.. Enumerable.Range(0, vertices)]);

        long Pairings(List<int> left)
        {
            if (left.Count == 0)
            {
                return 1;
            }

            if (left.Count % 2 != 0)
            {
                return 0;
            }

            var first = left[0];
            long found = 0;

            for (var other = 1; other < left.Count; other++)
            {
                if (!present.Contains((Math.Min(first, left[other]), Math.Max(first, left[other]))))
                {
                    continue;
                }

                List<int> rest = [.. left];
                rest.RemoveAt(other);
                rest.RemoveAt(0);
                found += Pairings(rest);
            }

            return found;
        }
    }
}
