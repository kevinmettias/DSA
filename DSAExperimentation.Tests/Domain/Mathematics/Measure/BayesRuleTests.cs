using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class BayesRuleTests
{
    // One in a hundred is ill. The test always finds the illness, and also finds it in a tenth of the healthy.
    [Fact]
    public void Posterior_OfAnIllnessAfterAPositiveTest_CountsTheHealthyFoundIll()
    {
        var after = BayesRule.Posterior([0.01, 0.99], [1.0, 0.1]);

        Assert.Equal(0.01 / 0.109, after[0], 1e-15);
        Assert.Equal(0.099 / 0.109, after[1], 1e-15);
    }

    // Laplace's rule of succession: with k + 1 urns, from none red to all red, all as likely, and k balls drawn that were all
    // red, the next is red with chance (k + 1)/(k + 2) as the number of urns grows.
    [Fact]
    public void Posterior_AfterOnlyRedBalls_GivesLaplacesRuleOfSuccession()
    {
        const int Urns = 20_000;
        const int Drawn = 9;
        double[] shares = [.. Enumerable.Range(0, Urns + 1).Select(urn => urn / (double)Urns)];
        double[] even = [.. shares.Select(_ => 1.0 / shares.Length)];

        var after = BayesRule.Posterior(even, [.. shares.Select(share => new[] { 1 - share, share })], Enumerable.Repeat(1, Drawn));
        var next = after.Zip(shares, (chance, share) => chance * share).Sum();

        Assert.Equal((Drawn + 1.0) / (Drawn + 2.0), next, 1e-4);
    }

    // Ten thousand tosses, each with a chance below 1, have a likelihood far below the smallest number.
    [Fact]
    public void Posterior_AfterALongSeries_DependsOnTheCountsOnly()
    {
        double[][] coins = [[0.5, 0.5], [0.49, 0.51], [0.4, 0.6]];
        int[] heads = [.. Enumerable.Repeat(1, 5020), .. Enumerable.Repeat(0, 4980)];
        int[] mixed = [.. heads.Index().OrderBy(toss => toss.Index * 7919L % 10_007).Select(toss => toss.Item)];

        var after = BayesRule.Posterior([0.2, 0.3, 0.5], coins, heads);
        var odds = Math.Log(after[1] / after[0]);

        Assert.Equal(Math.Log(1.5) + (5020 * Math.Log(0.51 / 0.5)) + (4980 * Math.Log(0.49 / 0.5)), odds, 1e-9);
        Assert.Equal(1, after.Sum(), 1e-14);
        Assert.All(after.Zip(BayesRule.Posterior([0.2, 0.3, 0.5], coins, mixed)), pair => Assert.Equal(pair.First, pair.Second, 1e-9));
    }

    [Fact]
    public void Posterior_AfterWhatNoHypothesisAllows_IsRefused()
    {
        Assert.Equal([0.0, 1.0], BayesRule.Posterior([0.5, 0.5], [0.0, 1e-300]));
        Assert.Throws<ArgumentException>(() => BayesRule.Posterior([0.5, 0.5], [0.0, 0.0]));
        Assert.Throws<ArgumentException>(() => BayesRule.Posterior([0.0, 1.0], [0.5, 0.0]));
        Assert.Throws<ArgumentException>(() => BayesRule.Posterior([0.5, 0.6], [0.5, 0.5]));
        Assert.Throws<ArgumentException>(() => BayesRule.Posterior([0.5, 0.5], [0.5]));
        Assert.Throws<ArgumentException>(() => BayesRule.Posterior([0.5, 0.5], [[1.0, 0.0], [0.0, 1.0]], [0, 1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => BayesRule.Posterior([1.0], [[1.0, 0.0], [0.0, 1.0]], [0]));
    }
}
