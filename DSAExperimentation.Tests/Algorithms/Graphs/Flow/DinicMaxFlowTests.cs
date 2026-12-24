using DSAExperimentation.Algorithms.Graphs.Flow;
using DSAExperimentation.DataStructures.Capabilities.Flow;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Flow;

public sealed class DinicMaxFlowTests
{
    [Fact]
    public void Compute_AlongAPathThroughEveryVertex_SendsWhatItsNarrowestEdgeTakes()
    {
        const int Last = 50_000;
        var network = Network(Last + 1, [.. Enumerable.Range(0, Last).Select(from => (from, from + 1, from == Last / 2 ? 3L : 7L))]);

        var result = default(DinicMaxFlow).Compute(network, Last + 1, 0, Last);

        Assert.Equal(3, result.MaximumFlow);
        Assert.True(FlowLaws.IsValid(network, result, Last + 1, 0, Last));
    }

    // Against the least capacity of the edges out of a set with the source and without the sink, over every such set.
    [Fact]
    public void Compute_OnRandomNetworks_IsTheCapacityOfTheNarrowestCut()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 300; round++)
        {
            var vertexCount = random.Next(2, 8);
            var edges = Enumerable.Range(0, random.Next(1, 20))
                .Select(_ => (From: random.Next(vertexCount), To: random.Next(vertexCount), Capacity: (long)random.Next(1, 10)))
                .Where(edge => edge.From != edge.To)
                .DistinctBy(edge => (edge.From, edge.To))
                .ToArray();
            var network = Network(vertexCount, edges);
            var narrowest = Enumerable.Range(0, 1 << vertexCount)
                .Where(set => Has(set, 0) && !Has(set, vertexCount - 1))
                .Min(set => edges.Where(edge => Has(set, edge.From) && !Has(set, edge.To)).Sum(edge => edge.Capacity));

            AssertFlow<DinicMaxFlow>(network, vertexCount, narrowest);
            AssertFlow<EdmondsKarpMaxFlow>(network, vertexCount, narrowest);
            AssertFlow<PushRelabelMaxFlow>(network, vertexCount, narrowest);
        }

        static bool Has(int set, int vertex) => (set >> vertex & 1) == 1;
    }

    [Fact]
    public void Compute_FromAVertexToItself_Throws()
    {
        var network = Network(2, [(0, 1, 1L)]);

        Assert.Throws<ArgumentOutOfRangeException>(() => default(DinicMaxFlow).Compute(network, 2, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => default(EdmondsKarpMaxFlow).Compute(network, 2, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => default(PushRelabelMaxFlow).Compute(network, 2, 0, 0));
    }

    private static void AssertFlow<TSolver>(WeightedAdjacencyArray<long> network, int vertexCount, long value)
        where TSolver : struct, IMaxFlow
    {
        var result = default(TSolver).Compute(network, vertexCount, 0, vertexCount - 1);

        Assert.Equal(value, result.MaximumFlow);
        Assert.True(FlowLaws.IsValid(network, result, vertexCount, 0, vertexCount - 1));
    }

    private static WeightedAdjacencyArray<long> Network(int vertexCount, (int From, int To, long Capacity)[] edges)
    {
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<(long Weight, int Target)>()).ToArray();

        foreach (var (from, to, capacity) in edges)
        {
            adjacency[from].Add((capacity, to));
        }

        return new WeightedAdjacencyArray<long>(adjacency);
    }
}
