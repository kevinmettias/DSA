using System.Numerics;
using DSAExperimentation.Transformations.ComplexFunctions;

namespace DSAExperimentation.Tests.Transformations.ComplexFunctions;

public sealed class PowerSeriesTests
{
    [Fact]
    public void Of_TheExponentialHasTheReciprocalFactorials()
    {
        var series = PowerSeries.Of(Complex.Exp, 0, 4, 20);
        var factorial = 1.0;

        for (var power = 0; power < series.Length; power++)
        {
            factorial *= Math.Max(1, power);
            Assert.True((series[power] - (1 / factorial)).Magnitude < 1e-13 * Math.Pow(4, -power) * 100, $"{power}");
        }
    }

    // z/(e^z - 1) has Bernoulli's numbers over the factorials: 1, -1/2, 1/12, 0, -1/720, 0, 1/30240.
    [Fact]
    public void Of_BernoullisFunctionHasBernoullisNumbers()
    {
        double[] expected = [1, -0.5, 1.0 / 12, 0, -1.0 / 720, 0, 1.0 / 30240];
        var series = PowerSeries.Of(z => z / (Complex.Exp(z) - 1), 0, 3, expected.Length);

        Assert.All(expected.Zip(series), pair => Assert.True((pair.First - pair.Second).Magnitude < 1e-12));
    }

    [Fact]
    public void Of_ALogarithmAboutAnotherPlace()
    {
        // log z about 2: log 2, 1/2, -1/8, 1/24.
        var series = PowerSeries.Of(Complex.Log, 2, 1.5, 4);

        Assert.All(new[] { Math.Log(2), 0.5, -0.125, 1.0 / 24 }.Zip(series), pair => Assert.True((pair.First - pair.Second).Magnitude < 1e-13));
    }

    // The circle goes through the pole itself, where the value is infinite.
    [Fact]
    public void Of_RefusesACircleThroughASingularity() =>
        Assert.Throws<InvalidOperationException>(() => PowerSeries.Of(z => 1 / z, 1, 1, 4));
}
