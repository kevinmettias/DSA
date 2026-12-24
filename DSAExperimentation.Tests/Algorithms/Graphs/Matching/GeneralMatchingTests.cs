using DSAExperimentation.Algorithms.Graphs.Matching;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Matching;

public sealed class GeneralMatchingTests
{
    // Against the largest matching found by trying every one. Graphs this dense are full of odd cycles inside odd cycles.
    [Fact]
    public void MaximumMatching_OnRandomGraphs_IsAsLargeAsAny()
    {
        var random = new Random(20261224);

        for (var graph = 0; graph < 2000; graph++)
        {
            var vertexCount = random.Next(2, 11);
            var edges = Enumerable.Range(0, random.Next(1, 2 * vertexCount))
                .Select(_ => (First: random.Next(vertexCount), Second: random.Next(vertexCount)))
                .Where(edge => edge.First != edge.Second)
                .ToArray();

            AssertMatching(vertexCount, edges, LargestSize((1 << vertexCount) - 1, edges));
        }
    }

    // The ten vertices of the Petersen graph can all be matched, although it has no bipartite part to search in: its shortest
    // cycles have five edges.
    [Fact]
    public void MaximumMatching_OfThePetersenGraph_IsPerfect() =>
        AssertMatching(
            10,
            [.. Enumerable.Range(0, 5).SelectMany(at => new[] { (at, (at + 1) % 5), (at, at + 5), (at + 5, ((at + 2) % 5) + 5) })],
            5);

    // Two triangles joined by a long path. The edges come so that the search first matches the path's inner pairs, and can
    // match the last two vertices only through both triangles and all of the path.
    [Fact]
    public void MaximumMatching_PassesTwoBlossomsAndALongPath()
    {
        const int Pairs = 1000;
        const int Length = 2 * Pairs;
        var path = Enumerable.Range(0, Pairs).Select(pair => (2 * pair, (2 * pair) + 1))
            .Concat(Enumerable.Range(0, Pairs - 1).Select(pair => ((2 * pair) + 1, (2 * pair) + 2)));
        (int, int)[] triangles =
        [
            (Length, Length + 1), (Length + 1, Length + 2), (Length + 2, Length), (Length, 0),
            (Length + 3, Length + 4), (Length + 4, Length + 5), (Length + 5, Length + 3), (Length + 3, Length - 1),
        ];

        AssertMatching(Length + 6, [.. path, .. triangles], Pairs + 3);
    }

    [Fact]
    public void MaximumMatching_RefusesAnEdgeOutsideTheGraphOrFromAVertexToItself()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GeneralMatching.MaximumMatching(2, [(0, 2)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => GeneralMatching.MaximumMatching(2, [(1, 1)]));
        Assert.Empty(GeneralMatching.MaximumMatching(0, []));
    }

    private static void AssertMatching(int vertexCount, (int First, int Second)[] edges, int size)
    {
        var mates = GeneralMatching.MaximumMatching(vertexCount, edges);
        var matched = Enumerable.Range(0, vertexCount).Where(vertex => mates[vertex] >= 0).ToArray();

        Assert.All(matched, vertex => Assert.Equal(vertex, mates[mates[vertex]]));
        Assert.All(matched, vertex => Assert.True(edges.Contains((vertex, mates[vertex])) || edges.Contains((mates[vertex], vertex))));
        Assert.Equal(2 * size, matched.Length);
    }

    // The lowest vertex left is matched with a neighbor or with none.
    private static int LargestSize(int left, (int First, int Second)[] edges)
    {
        if (left == 0)
        {
            return 0;
        }

        var lowest = System.Numerics.BitOperations.TrailingZeroCount(left);
        var rest = left & (left - 1);

        return edges.Select(edge => edge.First == lowest ? edge.Second : edge.Second == lowest ? edge.First : -1)
            .Where(other => other >= 0 && (rest >> other & 1) == 1)
            .Distinct()
            .Select(other => 1 + LargestSize(rest & ~(1 << other), edges))
            .Append(LargestSize(rest, edges))
            .Max();
    }
}
