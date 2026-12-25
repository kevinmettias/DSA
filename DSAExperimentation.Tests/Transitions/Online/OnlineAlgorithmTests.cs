using DSAExperimentation.Transitions.Online;
using DSAExperimentation.Transitions.Retention.Caches;

namespace DSAExperimentation.Tests.Transitions.Online;

// W5 online algorithms: paging strategies stay within the deterministic competitive factor of
// Belady's optimum on seeded requests; move-to-front stays within twice the offline list-update
// optimum; break-even ski rental stays within twice the offline optimum; double coverage stays
// within twice the k-server optimum and the first gap; secretary and MWU match their online bounds.
public sealed class OnlineAlgorithmTests
{
    [Fact]
    public void PagingStrategies_StayWithinCompetitiveBounds()
    {
        int[] requests = [1, 2, 3, 4, 1, 2, 5, 1, 2, 3, 4, 5];
        const int cache = 3;
        var offline = PagingAlgorithms.Belady(requests, cache);

        Assert.True(PagingAlgorithms.LeastRecentlyUsed(requests, cache) <= cache * offline + cache);
        Assert.True(PagingAlgorithms.FirstInFirstOut(requests, cache) <= cache * offline + cache);
        Assert.True(PagingAlgorithms.LeastFrequentlyUsed(requests, cache) <= cache * offline + cache);
        Assert.True(PagingAlgorithms.Marking(requests, cache) <= cache * offline + cache);
    }

    [Fact]
    public void MoveToFront_WithinTwiceOfflineOptimum()
    {
        int[] initial = [1, 2, 3];
        int[] requests = [3, 2, 1, 3, 2, 1];
        var online = ListUpdateAlgorithms.MoveToFrontCost(initial, requests);
        var offline = ListUpdateAlgorithms.OfflineOptimal(initial, requests);

        Assert.True(online <= 2 * offline);
    }

    [Fact]
    public void SkiRental_BreakEvenAndRandomized_WithinCompetitiveFactor()
    {
        const int rental = 2;
        const int buy = 10;

        for (var days = 1; days <= 10; days++)
        {
            var optimum = SkiRental.OfflineOptimal(rental, buy, days);
            Assert.True(SkiRental.BreakEven(rental, buy, days) <= 2 * optimum + 1);
            Assert.True(SkiRental.Randomized(rental, buy, days, 7) <= 2 * buy);
        }
    }

    [Fact]
    public void LineKServers_DoubleCoverageWithinCompetitiveFactor()
    {
        int[] initial = [0, 5];
        int[] requests = [1, 4, 2, 3, 0, 5, 1, 4];
        var offline = LineKServers.WorkFunctionOptimal(initial, requests);
        var online = LineKServers.DoubleCoverage(initial, requests);
        var workFunction = LineKServers.WorkFunctionOnline(initial, requests);
        Assert.True(workFunction >= offline);
        Assert.True(workFunction <= Math.Max(1, 2 * offline + 2));

        Assert.InRange(online, offline, (2 * offline) + 5);
    }

    [Fact]
    public void Secretary_AndMultiplicativeWeights_HoldTheirBounds()
    {
        int[] values = [1, 2, 3, 4, 5, 6, 7, 8];
        var selected = Secretary.ThresholdStrategy(values, 2);

        Assert.True(selected <= Secretary.OfflineOptimal(values));
        Assert.True(selected >= 3);

        double[][] losses =
        [
            [0.0, 1.0],
            [1.0, 0.0],
            [0.0, 1.0],
            [1.0, 0.0],
        ];
        var (algorithm, best) = MultiplicativeWeights.Run(losses, 0.5);
        var rounds = losses.Length;
        var experts = losses[0].Length;
        Assert.True(algorithm - best <= 0.5 * rounds + Math.Log(experts) / 0.5 + 1e-9);
    }

    // Outside the two servers only the nearer one moves; between them both move by the same distance.
    [Theory]
    [InlineData(-5, 5)]
    [InlineData(12, 2)]
    [InlineData(3, 6)]
    [InlineData(5, 10)]
    [InlineData(10, 0)]
    public void DoubleCoverage_MovesOneServerOutsideAndTwoBetween(int request, int cost)
    {
        Assert.Equal(cost, LineKServers.DoubleCoverage([0, 10], [request]));
    }

    // The potential of Chrobak and his coauthors, twice the matching to the optimum's servers and the gap between ours,
    // starts at the gap alone.
    [Fact]
    public void DoubleCoverage_CostsAtMostTwiceTheOptimumAndTheFirstGap()
    {
        var random = new Random(4);
        for (var trial = 0; trial < 300; trial++)
        {
            int[] initial = [random.Next(21), random.Next(21)];
            var requests = Enumerable.Range(0, 25).Select(_ => random.Next(21)).ToArray();
            var optimum = LineKServers.WorkFunctionOptimal(initial, requests);
            var gap = Math.Abs(initial[0] - initial[1]);

            Assert.InRange(LineKServers.DoubleCoverage(initial, requests), optimum, (2 * optimum) + gap);
        }
    }

    // The best list for the second sequence is the first one, left alone: 3 + 2 + 1, twice.
    [Theory]
    [InlineData(new[] { 1, 2 }, new[] { 2, 1 }, 3)]
    [InlineData(new[] { 1, 2, 3 }, new[] { 3, 2, 1, 3, 2, 1 }, 12)]
    [InlineData(new[] { 1, 2, 3 }, new[] { 3, 3, 3, 3 }, 6)]
    public void ListUpdate_OfflineOptimumMayLeaveTheItemWhereItIs(int[] initial, int[] requests, int cost)
    {
        Assert.Equal(cost, ListUpdateAlgorithms.OfflineOptimal(initial, requests));
    }

    // Sleator and Tarjan: moving to the front costs at most twice the optimum less one for each request.
    [Fact]
    public void MoveToFront_KeepsTheBoundOfSleatorAndTarjan()
    {
        var random = new Random(9);
        for (var trial = 0; trial < 60; trial++)
        {
            var requests = Enumerable.Range(0, 12).Select(_ => random.Next(4)).ToArray();
            var optimum = ListUpdateAlgorithms.OfflineOptimal([0, 1, 2, 3], requests);

            Assert.InRange(
                ListUpdateAlgorithms.MoveToFrontCost([0, 1, 2, 3], requests), optimum, (2 * optimum) - requests.Length);
        }
    }

    // Of six candidates in every order, letting two go by finds the best in (2/6)·(1/2 + 1/3 + 1/4 + 1/5) of the orders.
    [Fact]
    public void Secretary_FindsTheBestInAsManyOrdersAsTheFormulaSays()
    {
        var orders = Orders([1, 2, 3, 4, 5, 6]);

        Assert.Equal(720, orders.Count);
        Assert.Equal(308, orders.Count(order => Secretary.ThresholdStrategy(order, 2) == 6));
        Assert.Equal(2, Secretary.ThresholdStrategy([9, 1, 2], 1));
        Assert.Throws<ArgumentException>(() => Secretary.ThresholdStrategy([], 0));
    }

    private static List<int[]> Orders(int[] values) =>
        values.Length == 0
            ? [[]]
            : [.. values.SelectMany(first => Orders([.. values.Where(value => value != first)]).Select(rest => (int[])[first, .. rest]))];
}
