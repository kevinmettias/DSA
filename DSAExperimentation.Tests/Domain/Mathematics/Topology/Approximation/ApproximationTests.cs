using DSAExperimentation.Domain.Mathematics.Topology.Approximation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology.Approximation;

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

    // The item of weight 100 does not fit, so its value must not set the rounding of the others. The best that fits is 9 + 9.
    [Fact]
    public void Knapsack_FptasIgnoresItemsThatDoNotFit()
    {
        var instance = new KnapsackInstance([100, 4, 2, 2], [400, 11, 9, 9], 4);

        Assert.Equal(18, ExactOracles.Knapsack(instance));
        Assert.InRange(KnapsackApproximation.Fptas(instance, 0.1), 16.2, 18.0);
        Assert.Equal(0, KnapsackApproximation.Fptas(new KnapsackInstance([5], [7], 4), 0.1));
        Assert.Equal(0, KnapsackApproximation.Fptas(new KnapsackInstance([], [], 4), 0.1));

        // Polynomial in the number of items, so a capacity of two thousand million is no harder than one of four.
        var large = new KnapsackInstance([1_000_000_000, 500_000_000, 500_000_000], [11, 9, 9], 1_000_000_000);
        Assert.Equal(18, KnapsackApproximation.Fptas(large, 0.1));
    }

    [Fact]
    public void Knapsack_FptasKeepsItsBoundOnRandomInstances()
    {
        var random = new Random(12);
        for (var trial = 0; trial < 200; trial++)
        {
            var weights = Enumerable.Range(0, 8).Select(_ => random.Next(1, 40)).ToArray();
            var values = Enumerable.Range(0, 8).Select(_ => random.Next(0, 1_000)).ToArray();
            var instance = new KnapsackInstance(weights, values, random.Next(1, 100));
            var optimum = ExactOracles.Knapsack(instance);

            Assert.InRange(KnapsackApproximation.Fptas(instance, 0.25), 0.75 * optimum, optimum);
        }
    }

    // Without the matching the tour is the walk round the tree, which is only within twice the optimum.
    [Fact]
    public void Christofides_KeepsItsBoundWhereTheTreeAloneDoesNot()
    {
        var distances = DistancesBetween([new(12, 1), new(3, 3), new(5, 1), new(9, 2), new(15, 0), new(2, 0), new(14, 3)]);
        var optimum = TravelingSalesmanApproximation.Exact(distances);

        Assert.Equal(30.831, optimum, 1e-3);
        Assert.InRange(TravelingSalesmanApproximation.Christofides(distances), optimum - 1e-9, (1.5 * optimum) + 1e-9);
    }

    [Fact]
    public void Tours_KeepTheirBoundsOnRandomSites()
    {
        var random = new Random(31);
        for (var trial = 0; trial < 150; trial++)
        {
            var distances = DistancesBetween(
                [.. Enumerable.Range(0, 3 + (trial % 7)).Select(_ => new PlanarSite(random.Next(20), random.Next(5)))]);
            var optimum = TravelingSalesmanApproximation.Exact(distances);

            Assert.InRange(TravelingSalesmanApproximation.MstDouble(distances), optimum - 1e-9, (2.0 * optimum) + 1e-9);
            Assert.InRange(TravelingSalesmanApproximation.Christofides(distances), optimum - 1e-9, (1.5 * optimum) + 1e-9);
        }
    }

    [Fact]
    public void Tour_OfOneCityCostsNothing()
    {
        double[][] alone = [[0.0]];
        double[][] pair = [[0.0, 3.0], [3.0, 0.0]];

        Assert.Equal(0.0, TravelingSalesmanApproximation.Exact(alone));
        Assert.Equal(0.0, TravelingSalesmanApproximation.Christofides(alone));
        Assert.Equal(6.0, TravelingSalesmanApproximation.Exact(pair));
        Assert.Equal(6.0, TravelingSalesmanApproximation.Christofides(pair));
    }

    private static double[][] DistancesBetween(PlanarSite[] sites) =>
        [.. sites.Select(first => sites.Select(second => double.Hypot(first.X - second.X, first.Y - second.Y)).ToArray())];
}
