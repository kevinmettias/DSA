using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

// The least weight of a walk of so many edges, against every walk written out, and against the shortest-path searches
// once it may take as many edges as a path can have.
public sealed partial class ShortestWalkTests
{
    private const int Seed = 1958;
    private const int GraphCount = 60;
    private const int MostVertices = 6;
    private const int MostEdges = 4;

    [Fact]
    public void TryFindWeight_FewEdges_IsTheLeastOfEveryWalkThatShort()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var roads = RandomRoads(random, random.Next(1, MostVertices), leastWeight: -4);
            var goal = random.Next(roads.Count);

            for (var mostEdges = 0; mostEdges <= MostEdges; mostEdges++)
            {
                var walks = WeightsOfWalks(roads, 0, goal, mostEdges).ToList();

                Assert.Equal(walks.Count > 0, IsFound(roads, 0, goal, mostEdges, out var weight));
                Assert.Equal(walks.Count > 0 ? walks.Min() : 0, weight);
            }
        }
    }

    [Fact]
    public void TryFindWeight_AsManyEdgesAsAPathCanHave_IsTheShortestPath()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var roads = RandomRoads(random, random.Next(1, MostVertices), leastWeight: 0);
            var shortest = ShortestPath.Dijkstra<Roads, int, ListEdges<int, int>, int>(roads, 0);

            for (var goal = 0; goal < roads.Count; goal++)
            {
                Assert.Equal(shortest.TryGetValue(goal, out var expected), IsFound(roads, 0, goal, roads.Count - 1, out var weight));
                Assert.Equal(expected, weight);
            }
        }
    }

    // The cheaper way takes more edges, which is what a shortest-path search has no way to refuse.
    [Fact]
    public void TryFindWeight_TheCheapWayTakesTooManyEdges_TakesTheDearOne()
    {
        var roads = new Roads([[(1, 1), (9, 2)], [(1, 2)], []]);

        Assert.True(IsFound(roads, 0, 2, 1, out var direct));
        Assert.True(IsFound(roads, 0, 2, 2, out var through));
        Assert.Equal((9, 2), (direct, through));
    }

    [Fact]
    public void TryFindWeight_FewerThanNoEdges_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => IsFound(new Roads([[]]), 0, 0, -1, out _));

    private static bool IsFound(Roads roads, int start, int goal, int mostEdges, out int weight) =>
        ShortestWalk.TryFindWeight<Roads, int, ListEdges<int, int>, int>(roads, start, goal, mostEdges, out weight);

    private static IEnumerable<int> WeightsOfWalks(Roads roads, int from, int goal, int mostEdges)
    {
        if (from == goal)
        {
            yield return 0;
        }

        if (mostEdges == 0)
        {
            yield break;
        }

        foreach (var (weight, target) in roads.From(from))
        {
            foreach (var onward in WeightsOfWalks(roads, target, goal, mostEdges - 1))
            {
                yield return weight + onward;
            }
        }
    }

    private static Roads RandomRoads(Random random, int count, int leastWeight) =>
        new([
            .. Enumerable.Range(0, count).Select(_ =>
                Enumerable.Range(0, random.Next(4)).Select(_ => (random.Next(leastWeight, 10), random.Next(count))).ToList()),
        ]);

    private readonly struct Roads(List<(int Weight, int Target)>[] roads) : IWeightedSuccessors<int, ListEdges<int, int>, int>
    {
        public int Count => roads.Length;

        public List<(int Weight, int Target)> From(int vertex) => roads[vertex];

        public ListEdges<int, int> Successors(int vertex) => new(roads[vertex]);
    }
}
