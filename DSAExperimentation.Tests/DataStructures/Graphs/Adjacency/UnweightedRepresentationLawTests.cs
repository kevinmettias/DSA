using DSAExperimentation.Algorithms.Graphs.Walking;
using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Adjacency;

// The unweighted representations' laws over ISuccessors (program S), run by every representation built from one seeded
// simple directed graph - no repeated edge, since a bit matrix holds each pair once: each vertex's successors are its
// edges' targets, in any order, and the hop distances from every source agree with a breadth-first search over the
// edge list itself.
public abstract class UnweightedRepresentationLawTests<TSuccessors, TChildren>
    where TSuccessors : ISuccessors<int, TChildren>
    where TChildren : struct, IChildren<int>
{
    private const int Vertices = 60;
    private const int Edges = 240;
    private const int Seed = 4747;

    [Fact]
    public void Successors_OfEveryVertex_AreItsEdgesTargets()
    {
        var edges = SimpleEdges();
        var successors = Build(Vertices, edges);

        for (var vertex = 0; vertex < Vertices; vertex++)
        {
            var children = successors.Successors(vertex);
            int[] read = [.. Enumerable.Range(0, children.Count).Select(children.Get)];
            Assert.Equal(edges.Where(edge => edge.From == vertex).Select(edge => edge.To).Order(), read.Order());
        }
    }

    [Fact]
    public void DistancesFrom_EverySource_AgreeWithASearchOverTheEdgeList()
    {
        var edges = SimpleEdges();
        var successors = Build(Vertices, edges);

        for (var source = 0; source < Vertices; source++)
        {
            Assert.Equal(DistancesOverEdgeList(edges, source), HopDistanceReadings.DistancesFrom<TSuccessors, TChildren>(successors, Vertices, source));
        }
    }

    protected abstract TSuccessors Build(int vertexCount, IReadOnlyList<(int From, int To)> edges);

    private static (int From, int To)[] SimpleEdges()
    {
        var random = new Random(Seed);

        return [.. Enumerable.Range(0, Edges).Select(_ => (random.Next(Vertices), random.Next(Vertices))).Distinct()];
    }

    // A breadth-first search that scans the whole edge list for each vertex it leaves.
    private static int[] DistancesOverEdgeList((int From, int To)[] edges, int source)
    {
        var distances = Enumerable.Repeat(-1, Vertices).ToArray();
        distances[source] = 0;
        var frontier = new Queue<int>([source]);

        while (frontier.TryDequeue(out var vertex))
        {
            foreach (var edge in edges.Where(edge => edge.From == vertex && distances[edge.To] < 0))
            {
                distances[edge.To] = distances[vertex] + 1;
                frontier.Enqueue(edge.To);
            }
        }

        return distances;
    }
}
