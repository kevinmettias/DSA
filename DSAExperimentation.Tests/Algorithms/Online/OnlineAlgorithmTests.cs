using DSAExperimentation.Algorithms.Online;

namespace DSAExperimentation.Tests.Algorithms.Online;

// W5 online algorithms: paging strategies stay within the deterministic competitive factor of
// Belady's optimum on seeded requests; move-to-front stays within twice the offline list-update
// optimum; break-even ski rental stays within twice the offline optimum; double coverage stays
// within 4x the work-function k-server optimum; secretary and MWU match their online bounds.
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
        var offline = LineKServers.WorkFunctionOptimal(initial, requests, 5);
        var online = LineKServers.DoubleCoverage(initial, requests);
        var workFunction = LineKServers.WorkFunctionOnline(initial, requests, 5);
        Assert.True(workFunction >= offline);
        Assert.True(workFunction <= Math.Max(1, 2 * offline + 2));

        Assert.True(online <= 4 * offline);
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
}
