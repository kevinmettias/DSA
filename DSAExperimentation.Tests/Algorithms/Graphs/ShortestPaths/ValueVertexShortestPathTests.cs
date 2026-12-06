using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

using IntEdges = DSAExperimentation.DataStructures.Graphs.Contracts.Ordering.ListEdges<int, int>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.ShortestPaths;

// The weighted searches take any notnull vertex now that "no target" is a goal type, not a null vertex.
// Integer vertices are the case that needed it: vertex 0 is the default value, so a search that read a
// default as "no target" would stop - or never stop - at the wrong place. Dense Dijkstra keeps its state in
// arrays over the universe, and both forms are held to an independent relaxation reference.
public sealed class ValueVertexShortestPathTests
{
    private const int VertexCount = 40;
    private const int EdgeCount = 120;
    private const int MaxWeight = 9;
    private const int GraphCount = 10;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void Dijkstra_IntVertices_DenseAndHashedMatchTheRelaxationReference()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomGraph(random);
            var source = random.Next(VertexCount);
            var reference = RelaxationReference(adjacency, source);

            var dense = ShortestPath.Dijkstra<IntGraph, ArrayVertices<int>, int, IntEdges, int>(new IntGraph(adjacency), Universe, source);
            var hashed = ShortestPath.Dijkstra<IntGraph, int, IntEdges, int>(new IntGraph(adjacency), source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(reference[vertex] is not null, dense.TryGetValue(vertex, out var denseDistance));
                Assert.Equal(reference[vertex] is not null, hashed.TryGetValue(vertex, out var hashedDistance));
                Assert.Equal(reference[vertex] ?? 0, denseDistance);
                Assert.Equal(reference[vertex] ?? 0, hashedDistance);
            }
        }
    }

    // The decrease-key strategy against the same reference: each vertex held once in an indexed heap and
    // lowered in place must give the lazy core's distances, reached and unreached alike.
    [Fact]
    public void DijkstraByDecreaseKey_IntVertices_MatchesTheRelaxationReference()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomGraph(random);
            var source = random.Next(VertexCount);
            var reference = RelaxationReference(adjacency, source);

            var distances = ShortestPath.DijkstraByDecreaseKey<IntGraph, ArrayVertices<int>, int, IntEdges, int>(
                new IntGraph(adjacency), Universe, source);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.Equal(reference[vertex] is not null, distances.TryGetValue(vertex, out var distance));
                Assert.Equal(reference[vertex] ?? 0, distance);
            }
        }
    }

    [Fact]
    public void AStar_TowardVertexZero_FindsItRatherThanReadingItAsNoTarget()
    {
        // 3 -2-> 1 -2-> 0 and 3 -7-> 0: the target is vertex 0, the int default.
        var adjacency = Enumerable.Range(0, 4).Select(_ => new List<(int Weight, int Target)>()).ToArray();
        adjacency[3].Add((2, 1));
        adjacency[3].Add((7, 0));
        adjacency[1].Add((2, 0));

        var distance = ShortestPath.AStar<IntGraph, int, IntEdges, int, ZeroHeuristic<int, int>>(new IntGraph(adjacency), 3, 0);

        Assert.Equal(4, distance);
    }

    [Fact]
    public void AStar_IntVertexUnreachable_ReturnsNull()
    {
        var adjacency = Enumerable.Range(0, 3).Select(_ => new List<(int Weight, int Target)>()).ToArray();
        adjacency[0].Add((1, 1));

        Assert.Null(ShortestPath.AStar<IntGraph, int, IntEdges, int, ZeroHeuristic<int, int>>(new IntGraph(adjacency), 0, 2));
    }

    // Bellman-Ford's relaxation to a fixed point: independent of the priority queue and of the property maps.
    private static int?[] RelaxationReference(List<(int Weight, int Target)>[] adjacency, int source)
    {
        var distance = new int?[VertexCount];
        distance[source] = 0;

        for (var round = 0; round < VertexCount; round++)
        {
            for (var from = 0; from < VertexCount; from++)
            {
                if (distance[from] is not { } reached)
                {
                    continue;
                }

                foreach (var (weight, to) in adjacency[from])
                {
                    if (distance[to] is null || reached + weight < distance[to])
                    {
                        distance[to] = reached + weight;
                    }
                }
            }
        }

        return distance;
    }

    private static List<(int Weight, int Target)>[] RandomGraph(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        for (var edge = 0; edge < EdgeCount; edge++)
        {
            adjacency[random.Next(VertexCount)].Add((random.Next(MaxWeight + 1), random.Next(VertexCount)));
        }

        return adjacency;
    }

    private readonly struct IntGraph(List<(int Weight, int Target)>[] adjacency) : IWeightedSuccessors<int, IntEdges, int>
    {
        public IntEdges Successors(int vertex) => new(adjacency[vertex]);
    }
}
