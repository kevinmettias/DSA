using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class OverlappingGenerationsTests
{
    // With logarithmic utility the young save β/(1+β) of the wage whatever it earns, so with capital that wears out in a
    // generation the next capital is s·(1-α)·A·k^α/(1+n), and the steady state is its fixed point.
    [Theory]
    [InlineData(0.3, 0.6, 1.0, 0.0)]
    [InlineData(0.4, 1.0, 5.0, 0.5)]
    [InlineData(0.2, 0.9, 0.7, -0.2)]
    public void Capitals_WithLogarithmicUtility_FollowTheClosedForm(double share, double discount, double productivity, double growth)
    {
        var economy = new OverlappingGenerations(share, discount) { Productivity = productivity, PopulationGrowth = growth };
        var factor = discount / (1 + discount) * (1 - share) * productivity / (1 + growth);

        Assert.Equal(discount / (1 + discount), economy.SavingRate(3), 1e-15);

        foreach (var (now, next) in economy.Capitals(0.01).Take(60).Zip(economy.Capitals(0.01).Skip(1)))
        {
            Assert.Equal(1, next / (factor * Math.Pow(now, share)), 1e-12);
        }

        Assert.Equal(1, economy.SteadyState() / Math.Pow(factor, 1 / (1 - share)), 1e-12);
        Assert.Equal(1, economy.Capitals(0.01).ElementAt(60) / economy.SteadyState(), 1e-12);
        Assert.Equal(1, economy.Capitals(100).ElementAt(60) / economy.SteadyState(), 1e-12);
    }

    // Against a fine search over the part saved.
    [Theory]
    [InlineData(0.5)]
    [InlineData(1.0)]
    [InlineData(4.0)]
    public void SavingRate_GivesTheLargestLifetimeUtility(double riskAversion)
    {
        const double Discount = 0.7;
        const double Return = 2.5;
        var rate = new OverlappingGenerations(0.3, Discount, riskAversion).SavingRate(Return);

        var best = Enumerable.Range(1, 9999).Select(step => step / 10_000.0).MaxBy(part => Utility(1 - part) + (Discount * Utility(part * Return)));

        Assert.Equal(best, rate, 1e-4);

        double Utility(double consumption) =>
            riskAversion == 1 ? Math.Log(consumption) : Math.Pow(consumption, 1 - riskAversion) / (1 - riskAversion);
    }

    // The savings depend on the return, which depends on the savings. The capital found agrees with both, and the path leads to
    // the steady state from either side.
    [Theory]
    [InlineData(0.5, 0.3)]
    [InlineData(3.0, 0.0)]
    [InlineData(25.0, 1.0)]
    public void NextCapital_WithAnyUtility_IsWhatIsSavedAtTheReturnItEarns(double riskAversion, double depreciation)
    {
        var economy = new OverlappingGenerations(0.35, 0.8, riskAversion) { Depreciation = depreciation, PopulationGrowth = 0.2, Productivity = 3 };

        foreach (var capital in (double[])[1e-6, 0.01, 1, 50])
        {
            var next = economy.NextCapital(capital);
            Assert.Equal(1, economy.SavingRate(economy.Return(next)) * economy.Wage(capital) / (1.2 * next), 1e-12);
        }

        var steady = economy.SteadyState();
        Assert.Equal(1, economy.NextCapital(steady) / steady, 1e-12);
        Assert.Equal(1, economy.Capitals(steady / 100).ElementAt(80) / steady, 1e-9);
        Assert.Equal(1, economy.Capitals(steady * 100).ElementAt(80) / steady, 1e-9);
    }

    // For α = 1/3 and β = 1 the return in the steady state is α(1+β)(1+n)/((1-α)β) = 1 + n, just the golden rule. With a smaller
    // share of capital there is too much of it: everyone gets more when a little is eaten once and less is kept from then on.
    [Fact]
    public void IsInefficient_WhenLessCapitalWouldFeedEveryGenerationBetter()
    {
        var golden = new OverlappingGenerations(1.0 / 3, 1) { PopulationGrowth = 0.4 };
        Assert.Equal(1, golden.SteadyState() / golden.GoldenRule(), 1e-12);

        var wasteful = new OverlappingGenerations(0.2, 1) { PopulationGrowth = 0.4 };
        var frugal = new OverlappingGenerations(0.5, 1) { PopulationGrowth = 0.4 };
        Assert.True(wasteful.IsInefficient());
        Assert.False(frugal.IsInefficient());

        Assert.True(GainFromLessCapital(wasteful, wasteful.SteadyState()) > 0);
        Assert.True(GainFromLessCapital(frugal, frugal.SteadyState()) < 0);

        static double GainFromLessCapital(OverlappingGenerations economy, double steady)
        {
            var less = 0.99 * steady;

            Assert.True(economy.Consumption(steady, less) > economy.Consumption(steady, steady));

            return economy.Consumption(less, less) - economy.Consumption(steady, steady);
        }
    }

    [Fact]
    public void OverlappingGenerations_RefusesWhatIsNoEconomy()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new OverlappingGenerations(1, 0.5));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OverlappingGenerations(0.5, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OverlappingGenerations(0.5, 0.5, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new OverlappingGenerations(0.5, 0.5) { Depreciation = 1.5 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new OverlappingGenerations(0.5, 0.5) { PopulationGrowth = -1 });
        Assert.Throws<ArgumentOutOfRangeException>(() => new OverlappingGenerations(0.5, 0.5).NextCapital(0));
        Assert.Equal(double.PositiveInfinity, new OverlappingGenerations(0.5, 0.5) { Depreciation = 0 }.GoldenRule());
    }
}
