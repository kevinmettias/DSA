using DSAExperimentation.Algorithms.Graphs.Cuts;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Cuts;

public sealed class KargerMinCutTests
{
    private const int Seed = 20261223;

    [Fact]
    public void KargerMinCut_FindsTriangleAndCliqueMinCuts()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (2, 0)];
        Assert.Equal(2, KargerMinCut.MinCut(3, triangle, trials: 8));

        (int First, int Second)[] clique4 =
        [
            (0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3),
        ];
        Assert.Equal(3, KargerMinCut.MinCut(4, clique4, trials: 16));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(9)]
    public void SingleTrial_Cycle_AlwaysCutsExactlyTwoEdges(int vertexCount)
    {
        var cycle = Enumerable.Range(0, vertexCount).Select(vertex => (vertex, (vertex + 1) % vertexCount)).ToArray();

        // Contracting a cycle leaves a cycle, so every trial ends with two vertices joined by two edges.
        Assert.All(Enumerable.Range(1, 50), seed => Assert.Equal(2, KargerMinCut.SingleTrial(vertexCount, cycle, (ulong)seed)));
    }

    [Fact]
    public void MinCut_RandomMultigraphs_EqualsTheBestVertexBipartition()
    {
        var random = new Random(Seed);
        for (var round = 0; round < 120; round++)
        {
            var vertexCount = random.Next(2, 7);
            var edges = Enumerable.Range(0, random.Next(1, 13))
                .Select(_ => (First: random.Next(vertexCount), Second: random.Next(vertexCount)))
                .Where(edge => edge.First != edge.Second)
                .ToArray();

            Assert.Equal(BestBipartition(vertexCount, edges), KargerMinCut.MinCut(vertexCount, edges, trials: 300));
        }
    }

    [Fact]
    public void SingleTrial_SelfLoops_NeitherCrossTheCutNorStallTheContraction()
    {
        Assert.Equal(0, KargerMinCut.SingleTrial(3, [(0, 0)]));
        Assert.Equal(1, KargerMinCut.SingleTrial(2, [(0, 0), (0, 1), (1, 1)]));
    }

    private static int BestBipartition(int vertexCount, (int First, int Second)[] edges) =>
        Enumerable.Range(1, (1 << vertexCount) - 2)
            .Min(side => edges.Count(edge => ((side >> edge.First) & 1) != ((side >> edge.Second) & 1)));
}
