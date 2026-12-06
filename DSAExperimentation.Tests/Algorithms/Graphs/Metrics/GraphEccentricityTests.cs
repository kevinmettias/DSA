using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Metrics;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Metrics;

// Eccentricity by repeated breadth-first search over one reused, stamp-cleared workspace, held to a naive
// reference that allocates fresh state for every source: a stale distance from an earlier search would
// show as a wrong eccentricity here. Paths and one-way chains pin the diameter and radius definitions.
public sealed class GraphEccentricityTests
{
    private const int VertexCount = 15;
    private const int GraphCount = 40;
    private const int EdgePercent = 18;
    private const int Percent = 100;
    private const int PathLength = 5;
    private const int Seed = 2026;

    [Fact]
    public void Eccentricities_RandomDirectedGraphs_MatchAFreshSearchPerSource()
    {
        var random = new Random(Seed);
        var universe = Universe(VertexCount);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomDirected(random);

            var eccentricities = GraphEccentricity.Eccentricities<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(
                new IntSuccessors(adjacency), universe);

            Assert.Equal(Enumerable.Range(0, VertexCount).Select(source => NaiveEccentricity(adjacency, source)), eccentricities);
        }
    }

    [Fact]
    public void Path_HasDiameterOneLessThanItsLengthAndRadiusAtItsMiddle()
    {
        var adjacency = Enumerable.Range(0, PathLength)
            .Select(vertex => new List<int>(new[] { vertex - 1, vertex + 1 }.Where(next => next is >= 0 and < PathLength)))
            .ToArray();
        var successors = new IntSuccessors(adjacency);
        var universe = Universe(PathLength);

        Assert.Equal([4, 3, 2, 3, 4], GraphEccentricity.Eccentricities<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe));
        Assert.Equal(4, GraphEccentricity.Diameter<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe));
        Assert.Equal(2, GraphEccentricity.Radius<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe));
    }

    // 0 -> 1 -> 2: only 0 reaches every vertex, so the diameter is undefined while the radius is 0's eccentricity.
    [Fact]
    public void OneWayChain_HasNoDiameterButARadius()
    {
        List<int>[] adjacency = [[1], [2], []];
        var successors = new IntSuccessors(adjacency);
        var universe = Universe(3);

        Assert.Equal([2, null, null], GraphEccentricity.Eccentricities<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe));
        Assert.Null(GraphEccentricity.Diameter<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe));
        Assert.Equal(2, GraphEccentricity.Radius<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe));
    }

    [Fact]
    public void EmptyGraph_HasNoDiameterOrRadius()
    {
        Assert.Null(GraphEccentricity.Diameter<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(new IntSuccessors([]), Universe(0)));
        Assert.Null(GraphEccentricity.Radius<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(new IntSuccessors([]), Universe(0)));
    }

    private static int? NaiveEccentricity(List<int>[] adjacency, int source)
    {
        var distance = Enumerable.Repeat(-1, adjacency.Length).ToArray();
        var pending = new Queue<int>([source]);
        distance[source] = 0;

        while (pending.TryDequeue(out var vertex))
        {
            foreach (var next in adjacency[vertex].Where(next => distance[next] < 0))
            {
                distance[next] = distance[vertex] + 1;
                pending.Enqueue(next);
            }
        }

        return distance.Contains(-1) ? null : distance.Max();
    }

    private static List<int>[] RandomDirected(Random random)
        => [.. Enumerable.Range(0, VertexCount).Select(_ => Enumerable.Range(0, VertexCount).Where(_ => random.Next(Percent) < EdgePercent).ToList())];

    private static ArrayVertices<int> Universe(int count) => new([.. Enumerable.Range(0, count)]);

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
