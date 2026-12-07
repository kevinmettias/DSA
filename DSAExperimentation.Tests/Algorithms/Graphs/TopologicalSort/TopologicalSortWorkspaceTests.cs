using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

using IntQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;
using Frontier = DSAExperimentation.Algorithms.Graphs.TopologicalSort.QueueReadyFrontier<
    int, DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>>;
using StampedInDegree = DSAExperimentation.DataStructures.Graphs.Properties.StampedDenseVertexMap<
    int, int, DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<int>>;
using TopologicalSortOperations = DSAExperimentation.Algorithms.Graphs.TopologicalSort.TopologicalSort;

namespace DSAExperimentation.Tests.Algorithms.Graphs.TopologicalSort;

// The sort's workspace overload over the successor chain (round 9, I2): one ready frontier and one
// stamped in-degree map, allocated once, serve every random graph - DAGs, and graphs with a cycle - with
// the map cleared in O(1) between runs. Each outcome and ordering is the hashed overload's, and the
// frontier ends every run empty, the refused cycles included, so it is ready for the next. A frontier
// that does not start empty is refused.
public sealed class TopologicalSortWorkspaceTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 40;
    private const int EdgePercent = 12;
    private const int Percent = 100;
    private const int CyclicEvery = 4;
    private const int Seed = 2026;

    private static readonly ArrayVertices<int> Universe = new([.. Enumerable.Range(0, VertexCount)]);

    [Fact]
    public void OneWorkspace_ServesEveryGraph()
    {
        var random = new Random(Seed);
        var frontier = new Frontier(new IntQueue());
        var inDegree = new StampedInDegree(Universe);
        var refused = 0;

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var adjacency = RandomDag(random);
            if (graph % CyclicEvery == 0)
            {
                adjacency[VertexCount - 1].Add(0);
            }

            var successors = new IntSuccessors(adjacency);
            inDegree.Clear();

            var expected = TopologicalSortOperations.TrySort<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(
                successors, Universe, out var expectedOrdering);
            var sorted = TopologicalSortOperations.TrySort<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, Frontier, StampedInDegree>(
                successors, Universe, frontier, inDegree, out var ordering);

            Assert.Equal(expected, sorted);
            Assert.Equal(expectedOrdering, ordering);
            Assert.Equal(0, frontier.Count);
            refused += sorted ? 0 : 1;
        }

        Assert.InRange(refused, 1, GraphCount - 1);
    }

    [Fact]
    public void AFrontierThatIsNotEmpty_IsRefused()
    {
        var frontier = new Frontier(new IntQueue());
        frontier.Release(0);

        Assert.Throws<ArgumentException>(() =>
            TopologicalSortOperations.TrySort<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, Frontier, StampedInDegree>(
                new IntSuccessors(RandomDag(new Random(Seed))), Universe, frontier, new StampedInDegree(Universe), out _));
    }

    // Edges only from a lower index to a higher one, so the graph is a DAG; every fourth graph also gets
    // an edge from the last vertex back to the first, which closes a cycle whenever a path joins them.
    private static List<int>[] RandomDag(Random random)
        => [.. Enumerable.Range(0, VertexCount)
            .Select(from => Enumerable.Range(from + 1, VertexCount - from - 1).Where(_ => random.Next(Percent) < EdgePercent).ToList())];

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
