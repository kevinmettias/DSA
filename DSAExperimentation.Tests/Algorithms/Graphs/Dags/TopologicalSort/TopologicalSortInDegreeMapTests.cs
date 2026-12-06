using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

using DenseInDegree = DSAExperimentation.DataStructures.Graphs.Contracts.Properties.DenseVertexMap<
    DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode, int,
    DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.ArrayVertices<DSAExperimentation.Tests.DataStructures.Graphs.Fixtures.TestNode>>;
using TopologicalSortOperations = DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort.TopologicalSort;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Dags.TopologicalSort;

// The in-degree counts in a caller's property map: a DenseVertexMap over the universe must order every
// random DAG exactly as the hashed universe overload does - both release first-ready, first-out - and
// refuse a cycle the same way.
public sealed class TopologicalSortInDegreeMapTests
{
    private const int VertexCount = 30;
    private const int GraphCount = 30;
    private const int EdgePercent = 15;
    private const int Percent = 100;
    private const int Seed = 2026;

    [Fact]
    public void TrySort_WithADenseInDegreeMap_OrdersAsTheHashedOverload()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            var nodes = RandomDag(random);
            var universe = new ArrayVertices<TestNode>(nodes);

            Assert.True(TopologicalSortOperations.TrySort<ArrayVertices<TestNode>, TestNode, TestTopology, ListChildren<TestNode>>(
                universe, out var expected));
            Assert.True(TopologicalSortOperations.TrySort<ArrayVertices<TestNode>, TestNode, TestTopology, ListChildren<TestNode>, DenseInDegree>(
                universe, new DenseInDegree(universe), out var ordering));

            Assert.Equal(expected, ordering);
        }
    }

    [Fact]
    public void TrySort_WithADenseInDegreeMap_RefusesACycle()
    {
        var a = new TestNode("A");
        var b = new TestNode("B");
        a.Children.Add(b);
        b.Children.Add(a);
        var universe = new ArrayVertices<TestNode>([a, b]);

        Assert.False(TopologicalSortOperations.TrySort<ArrayVertices<TestNode>, TestNode, TestTopology, ListChildren<TestNode>, DenseInDegree>(
            universe, new DenseInDegree(universe), out _));
    }

    private static TestNode[] RandomDag(Random random)
    {
        var nodes = Enumerable.Range(0, VertexCount).Select(index => new TestNode($"n{index}")).ToArray();
        var precedence = nodes.OrderBy(_ => random.Next()).ToArray();

        for (var from = 0; from < VertexCount; from++)
        {
            for (var to = from + 1; to < VertexCount; to++)
            {
                if (random.Next(Percent) < EdgePercent)
                {
                    precedence[from].Children.Add(precedence[to]);
                }
            }
        }

        return nodes;
    }
}
