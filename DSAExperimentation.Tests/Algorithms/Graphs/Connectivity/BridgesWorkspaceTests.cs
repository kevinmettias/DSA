using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;

using StampedIndex = DSAExperimentation.DataStructures.Graphs.Properties.StampedDenseVertexMap<
    int, int, DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<int>>;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// The bridges' workspace overload (round 9, I2): one pair of stamped maps over a shared universe,
// allocated once, serves every random undirected graph - trees, cycles, parallel edges, several
// components - cleared in O(1) between runs. Each run reports the hashed overload's bridges and
// articulation points in the same order, and leaves every vertex's discovery index and low-link set.
public sealed class BridgesWorkspaceTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 40;
    private const int MaxEdges = 45;
    private const int Seed = 2026;

    [Fact]
    public void OneWorkspace_ServesEveryGraph()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);
        var discoveryIndex = new StampedIndex(universe);
        var lowLink = new StampedIndex(universe);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var successors = new IntSuccessors(RandomUndirected(random));
            discoveryIndex.Clear();
            lowLink.Clear();

            var expected = BridgesAndArticulationPoints.Find<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe);
            var found = BridgesAndArticulationPoints.Find<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>, StampedIndex, StampedIndex>(
                successors, universe, discoveryIndex, lowLink);

            Assert.Equal(expected.Bridges, found.Bridges);
            Assert.Equal(expected.ArticulationPoints, found.ArticulationPoints);

            for (var vertex = 0; vertex < VertexCount; vertex++)
            {
                Assert.True(discoveryIndex.TryGetValue(vertex, out _));
                Assert.True(lowLink.TryGetValue(vertex, out _));
            }
        }
    }

    private static List<int>[] RandomUndirected(Random random)
    {
        var adjacency = Enumerable.Range(0, VertexCount).Select(_ => new List<int>()).ToArray();

        for (var edge = random.Next(MaxEdges); edge > 0; edge--)
        {
            var (a, b) = (random.Next(VertexCount), random.Next(VertexCount));
            if (a != b)
            {
                adjacency[a].Add(b);
                adjacency[b].Add(a);
            }
        }

        return adjacency;
    }

    private readonly struct IntSuccessors(List<int>[] adjacency) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(adjacency[vertex]);
    }
}
