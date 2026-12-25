using DSAExperimentation.Relations.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths;

public sealed class ContractionHierarchyTests
{
    private const int Seed = 20261225;
    private const int Trials = 400;

    [Fact]
    public void Distance_RandomGraphs_IsTheRelaxedDistance()
    {
        var random = new Random(Seed);
        var shortcuts = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var count = random.Next(1, 9);
            var edges = Enumerable.Range(0, random.Next(0, 20))
                .Select(_ => (random.Next(count), random.Next(count), random.Next(0, 10)))
                .ToArray();
            var hierarchy = new ContractionHierarchy(count, edges);
            shortcuts += hierarchy.ShortcutCount;

            for (var source = 0; source < count; source++)
            {
                var expected = DistancesFrom(count, edges, source);
                Assert.Equal(expected, Enumerable.Range(0, count).Select(target => hierarchy.Distance(source, target)));
            }
        }

        Assert.InRange(shortcuts, 1, int.MaxValue);
    }

    // Vertex 0 has the fewest edges and is taken out first. The way 1, 0, 2 is 2 long, and every other two vertices are joined
    // by an edge of 2, so the one shortcut there can be is from 1 to 2.
    [Theory]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    public void ShortcutCount_CountsOnlyWhatADistanceNeeds(int directly, int expected)
    {
        (int From, int To, int Weight)[] edges =
        [
            (1, 0, 1), (0, 2, 1),
            .. from one in Enumerable.Range(1, 4)
               from other in Enumerable.Range(1, 4)
               where one != other
               select (one, other, (one, other) == (1, 2) ? directly : 2),
        ];

        Assert.Equal(expected, new ContractionHierarchy(5, edges).ShortcutCount);
    }

    [Fact]
    public void VerticesMet_FromEndToEndOfALine_IsAFewOfThem()
    {
        const int Length = 256;
        var hierarchy = new ContractionHierarchy(Length, [.. Enumerable.Range(0, Length - 1).SelectMany(at => new[] { (at, at + 1, 1), (at + 1, at, 1) })]);

        Assert.Equal(Length - 1, hierarchy.Distance(0, Length - 1));
        Assert.InRange(hierarchy.VerticesMet(0, Length - 1), 2, Length / 8);
    }

    [Fact]
    public void Constructor_ANegativeWeight_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new ContractionHierarchy(2, [(0, 1, -1)]));

    private static int?[] DistancesFrom(int count, (int From, int To, int Weight)[] edges, int source)
    {
        var distances = new int?[count];
        distances[source] = 0;

        for (var round = 0; round < count; round++)
        {
            foreach (var (from, to, weight) in edges)
            {
                if (distances[from] + weight is { } through && !(distances[to] <= through))
                {
                    distances[to] = through;
                }
            }
        }

        return distances;
    }
}
