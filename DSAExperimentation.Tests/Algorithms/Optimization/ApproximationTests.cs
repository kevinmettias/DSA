using DSAExperimentation.Algorithms.Optimization;
using DSAExperimentation.Domain.Mathematics.Optimization;

namespace DSAExperimentation.Tests.Algorithms.Optimization;

// W4 approximation laws: FPTAS knapsack meets (1-ε) OPT; greedy set cover ≤ ln n · OPT; vertex
// cover via maximal matching ≤ 2 OPT; bin packing heuristics return feasible bin counts; farthest-
// first k-center ≤ 2 OPT; and MST-double/Christofides TSP tours satisfy their 2x/1.5x bounds on a
// small metric instance.
public sealed class ApproximationTests
{
    [Fact]
    public void Knapsack_FptasMatchesExactWithinBound()
    {
        var instance = new KnapsackInstance([2, 3, 4, 5], [3, 4, 5, 6], 5);
        var optimum = ExactOracles.Knapsack(instance);
        var approximated = KnapsackApproximation.Fptas(instance, 0.1);

        Assert.Equal(7, optimum);
        Assert.True(approximated >= (1.0 - 0.1) * optimum - 1e-9);
    }

    [Fact]
    public void SetCover_AndVertexCover_RespectRatioBounds()
    {
        var cover = new SetCoverInstance(4, [[0, 1], [2, 3], [1, 2], [3]]);
        var greedy = SetCoverApproximation.Greedy(cover);
        var optimum = ExactOracles.SetCover(cover);
        var graph = new UndirectedGraphInstance(5, [new(0, 1, 1), new(1, 2, 1), new(2, 3, 1), new(3, 4, 1)]);
        var vertexCover = GraphApproximation.VertexCoverByMaximalMatching(graph);
        var vertexOptimum = ExactOracles.VertexCover(graph);

        Assert.True(greedy.Count <= Math.Ceiling(Math.Log(4) * optimum));
        Assert.True(vertexCover.Count <= 2 * vertexOptimum);
        Assert.All(graph.Edges, edge =>
            Assert.True(vertexCover.Contains(edge.First) || vertexCover.Contains(edge.Second)));
    }

    [Fact]
    public void BinPackingHeuristics_ReturnFeasibleCounts()
    {
        int[] items = [2, 5, 4, 7, 1, 3, 8];
        const int capacity = 10;

        Assert.InRange(GraphApproximation.FirstFit(items, capacity), 4, 7);
        Assert.InRange(GraphApproximation.BestFit(items, capacity), 4, 7);
        Assert.InRange(GraphApproximation.NextFit(items, capacity), 4, 8);
    }

    [Fact]
    public void KCenter_FarthestFirstWithinTwiceOptimum()
    {
        PlanarSite[] sites = [new(0, 0), new(1, 0), new(4, 0), new(5, 0)];
        var (_, radius) = KCenterApproximation.FarthestFirst(sites, 2);
        var optimum = KCenterApproximation.ExactRadius(sites, 2);

        Assert.True(radius <= (2.0 * optimum) + 1e-9);
    }

    [Fact]
    public void TspApproximations_RespectMetricRatioBounds()
    {
        PlanarSite[] sites = [new(0, 0), new(2, 0), new(2, 2), new(0, 2)];
        var distances = new double[sites.Length][];

        for (var first = 0; first < sites.Length; first++)
        {
            distances[first] = new double[sites.Length];

            for (var second = 0; second < sites.Length; second++)
            {
                distances[first][second] = Math.Sqrt(
                    Math.Pow(sites[first].X - sites[second].X, 2.0)
                    + Math.Pow(sites[first].Y - sites[second].Y, 2.0));
            }
        }

        var optimum = TravelingSalesmanApproximation.Exact(distances);
        var doubled = TravelingSalesmanApproximation.MstDouble(distances);
        var christofides = TravelingSalesmanApproximation.Christofides(distances);

        Assert.True(optimum <= 8.0 + 1e-9);
        Assert.True(doubled <= (2.0 * optimum) + 1e-9);
        Assert.True(christofides <= (1.5 * optimum) + 1e-9);
    }
}
