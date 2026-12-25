using DSAExperimentation.Domain.Science.Economics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.Domain.Science.Economics;

public sealed class SingleParameterMechanismTests
{
    private static readonly double[] Values = [1, 2, 3];
    private static readonly double[] Uniform = [1.0 / 3, 1.0 / 3, 1.0 / 3];

    // A posted price of 2 against a value of 1, 2 or 3: two buyers in three pay 2, so the revenue is 4/3.
    [Fact]
    public void PostedPrice_IsPaidByEveryoneWhoBuys()
    {
        var mechanism = new SingleParameterMechanism(Values, Uniform, Chances(0, 1, 1));

        AssertClose([0, 2, 2], mechanism.Payments());
        AssertClose([-1, 1, 3], mechanism.VirtualValues());
        Assert.Equal(4.0 / 3.0, mechanism.ExpectedRevenue(), 12);
        Assert.Equal(4.0 / 3.0, mechanism.ExpectedVirtualSurplus(), 12);
    }

    [Fact]
    public void Payments_MakeTruthBestAndNoLargerOnesDo()
    {
        var mechanism = new SingleParameterMechanism([1, 2, 5, 7], [0.1, 0.4, 0.3, 0.2], Chances(0.1, 0.3, 0.3, 0.9));
        var payments = mechanism.Payments();

        // 1·0.1, then 2·0.3 − 0.1, the same again, and 7·0.9 − (0.1 + 0.9 + 0.6).
        AssertClose([0.1, 0.5, 0.5, 4.7], payments);
        Assert.True(mechanism.IsTruthful(payments));
        Assert.True(mechanism.IsTruthful([0, 0.4, 0.4, 4.6]));
        Assert.All(Enumerable.Range(0, payments.Length), index =>
        {
            double[] raised = [.. payments];
            raised[index] += 0.01;
            Assert.False(mechanism.IsTruthful(raised));
        });
        Assert.Equal(mechanism.ExpectedRevenue(), mechanism.ExpectedVirtualSurplus(), 12);
    }

    // Myerson's auction serves the values whose virtual value is positive. No other monotone rule earns more.
    [Fact]
    public void ServingPositiveVirtualValues_EarnsTheMost()
    {
        double[] values = [1, 2, 4, 5];
        double[] probabilities = [0.4, 0.1, 0.3, 0.2];
        var levels = Enumerable.Range(0, 5).Select(level => level / 4.0).ToArray();
        var revenues =
            from first in levels
            from second in levels.Where(level => level >= first)
            from third in levels.Where(level => level >= second)
            from fourth in levels.Where(level => level >= third)
            select new SingleParameterMechanism(values, probabilities, Chances(first, second, third, fourth)).ExpectedRevenue();
        var virtualValues = new SingleParameterMechanism(values, probabilities, Chances(0, 0, 0, 0)).VirtualValues();
        var best = new SingleParameterMechanism(
            values, probabilities, [.. virtualValues.Select(value => value > 0 ? UnitInterval.One : UnitInterval.Zero)]);

        // The posted price 4 sells to half of the buyers.
        Assert.Equal(2.0, best.ExpectedRevenue(), 12);
        Assert.Equal(best.ExpectedRevenue(), revenues.Max(), 12);
    }

    [Fact]
    public void WinningLessOftenAtAHigherValue_IsRefused() =>
        Assert.Throws<ArgumentException>(() => new SingleParameterMechanism(Values, Uniform, Chances(1, 0, 1)));

    private static UnitInterval[] Chances(params double[] chances) => [.. chances.Select(chance => new UnitInterval(chance))];

    private static void AssertClose(double[] expected, double[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 12));
    }
}
