using DSAExperimentation.Algorithms.Graphs.Flow;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Flow;

// Minimum-cost flow by successive shortest augmenting paths.
public sealed class MinCostFlowTests
{
    [Fact]
    public void Compute_SendsCheapestFlowFirst()
    {
        (int From, int To, long Capacity, long Cost)[] edges =
        [
            (0, 1, 2, 1),
            (1, 2, 2, 2),
            (0, 2, 1, 5),
        ];

        Assert.Equal(new MinCostFlowResult(2, 6), MinCostFlow.Compute(3, edges, 0, 2, 2));
        Assert.Equal(new MinCostFlowResult(3, 11), MinCostFlow.Compute(3, edges, 0, 2, 3));
        Assert.Equal(new MinCostFlowResult(3, 11), MinCostFlow.Compute(3, edges, 0, 2, 4));
    }

    // One unit costs 2 along 0, 1, 2. The cycle 1, 3, 1 earns 2 per unit and has room for two units.
    [Fact]
    public void Compute_FillsNegativeCostCycles()
    {
        (int From, int To, long Capacity, long Cost)[] edges =
        [
            (0, 1, 1, 1),
            (1, 2, 1, 1),
            (1, 3, 2, -3),
            (3, 1, 2, 1),
        ];

        Assert.Equal(new MinCostFlowResult(1, -2), MinCostFlow.Compute(4, edges, 0, 2, 1));
        Assert.Equal(new MinCostFlowResult(0, -4), MinCostFlow.Compute(4, edges, 0, 2, 0));
    }

    // Small random networks with parallel, opposite and negative edges against every integral flow.
    [Fact]
    public void Compute_MatchesEveryIntegralFlowOnSmallNetworks()
    {
        var random = new Random(20261223);

        for (var network = 0; network < 400; network++)
        {
            var vertexCount = random.Next(2, 5);
            var edges = Enumerable.Range(0, random.Next(1, 7))
                .Select(_ => (
                    From: random.Next(vertexCount),
                    To: random.Next(vertexCount),
                    Capacity: (long)random.Next(3),
                    Cost: (long)random.Next(-4, 5)))
                .ToArray();
            var desired = random.Next(5);

            Assert.Equal(
                BestFlow(vertexCount, edges, desired),
                MinCostFlow.Compute(vertexCount, edges, 0, vertexCount - 1, desired));
        }
    }

    // The largest net flow out of vertex 0 up to the desired one, then the least cost for it.
    private static MinCostFlowResult BestFlow(
        int vertexCount, (int From, int To, long Capacity, long Cost)[] edges, long desired)
    {
        var best = new MinCostFlowResult(-1, 0);
        Extend(0, new long[vertexCount], 0);
        return best;

        void Extend(int index, long[] net, long cost)
        {
            if (index == edges.Length)
            {
                var conserved = net.Skip(1).SkipLast(1).All(value => value == 0);
                if (conserved && net[0] >= 0 && net[0] <= desired
                    && (net[0] > best.Flow || (net[0] == best.Flow && cost < best.Cost)))
                {
                    best = new MinCostFlowResult(net[0], cost);
                }

                return;
            }

            var edge = edges[index];
            for (long amount = 0; amount <= edge.Capacity; amount++)
            {
                var next = (long[])net.Clone();
                next[edge.From] += amount;
                next[edge.To] -= amount;
                Extend(index + 1, next, cost + (amount * edge.Cost));
            }
        }
    }
}
