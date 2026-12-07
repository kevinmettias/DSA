using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;

using StampedIndex = DSAExperimentation.DataStructures.Graphs.Properties.StampedDenseVertexMap<
    int, int, DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<int>>;
using StampedSet = DSAExperimentation.DataStructures.Graphs.Properties.StampedDenseVertexSet<
    int, DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<int>>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Tarjan's workspace overload (round 9, I2): one set of stamped maps over a shared universe, allocated
// once, serves the search of every random directed graph, cleared in O(1) between runs. Each run returns
// the hashed overload's components in the same order and leaves what the workspace rule says it leaves:
// every vertex's discovery index and low-link set, and the on-stack set empty again.
public sealed class TarjanWorkspaceTests
{
    private const int VertexCount = 40;
    private const int GraphCount = 40;
    private const int EdgePercent = 6;
    private const int Percent = 100;
    private const int Seed = 2026;

    [Fact]
    public void OneWorkspace_ServesEveryGraph()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);
        var discoveryIndex = new StampedIndex(universe);
        var lowLink = new StampedIndex(universe);
        var onStack = new StampedSet(universe);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var successors = new IntSuccessors(RandomDirected(random));
            discoveryIndex.Clear();
            lowLink.Clear();
            onStack.Clear();

            var expected = StronglyConnectedComponents.Tarjan<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe);
            var components = StronglyConnectedComponents.Tarjan<
                IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, StampedIndex, StampedIndex, StampedSet>(
                successors, universe, discoveryIndex, lowLink, onStack);

            Assert.Equal(expected, components);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.True(discoveryIndex.TryGetValue(vertex, out _));
                Assert.True(lowLink.TryGetValue(vertex, out _));
                Assert.False(onStack.Contains(vertex));
            }
        }
    }

    private static List<int>[] RandomDirected(Random random)
        => [.. Enumerable.Range(0, VertexCount).Select(_ => Enumerable.Range(0, VertexCount).Where(_ => random.Next(Percent) < EdgePercent).ToList())];

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
