using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Connectivity;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Connectivity;

// Bridges and articulation points over a dense universe keep the discovery index and low-link in arrays;
// the property maps are the only difference from the hashed universe overload, which walks in the same
// order, so on random undirected graphs - trees, cycles, parallel edges, several components - both must
// report the same bridges and articulation points in the same order.
public sealed class BridgesDenseTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 40;
    private const int MaxEdges = 45;
    private const int Seed = 2026;

    [Fact]
    public void FindDense_RandomUndirectedGraphs_ReportsWhatTheHashedOverloadReports()
    {
        var random = new Random(Seed);
        var universe = new ArrayVertices<int>([.. Enumerable.Range(0, VertexCount)]);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var successors = new IntSuccessors(RandomUndirected(random));

            var hashed = BridgesAndArticulationPoints.Find<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe);
            var dense = BridgesAndArticulationPoints.FindDense<IntSuccessors, ArrayVertices<int>, int, ListChildren<int>>(successors, universe);

            Assert.Equal(hashed.Bridges, dense.Bridges);
            Assert.Equal(hashed.ArticulationPoints, dense.ArticulationPoints);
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
