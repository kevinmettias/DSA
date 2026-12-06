using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Tarjan over a dense universe keeps its index, low-link and on-stack state in arrays; the property maps
// are the only difference from the hashed universe overload, which walks in the same order, so on random
// directed graphs - cycles, self-loops, many small components - both must return the same components in
// the same order.
public sealed class TarjanDenseTests
{
    private const int VertexCount = 40;
    private const int GraphCount = 40;
    private const int EdgePercent = 6;
    private const int Percent = 100;
    private const int Seed = 2026;

    [Fact]
    public void TarjanDense_RandomDirectedGraphs_ReturnsTheHashedOverloadsComponents()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var successors = new IntSuccessors(RandomDirected(random));

            var hashed = StronglyConnectedComponents.Tarjan<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe);
            var dense = StronglyConnectedComponents.TarjanDense<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe);

            Assert.Equal(hashed, dense);
            Assert.Equal(VertexCount, dense.Sum(component => component.Count));
        }
    }

    private static List<int>[] RandomDirected(Random random)
        => [.. Enumerable.Range(0, VertexCount).Select(_ => Enumerable.Range(0, VertexCount).Where(_ => random.Next(Percent) < EdgePercent).ToList())];

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
