using System.Numerics;
using DSAExperimentation.Transformations.ComplexFunctions;

namespace DSAExperimentation.Tests.Transformations.ComplexFunctions;

public sealed class PadeApproximantTests
{
    // Padé's own table for the exponential.
    [Fact]
    public void Of_TheExponentialIsPadesTable()
    {
        double[] series = [1, 1, 1.0 / 2, 1.0 / 6, 1.0 / 24];
        var approximant = PadeApproximant.Of(series, 2, 2);

        AssertNear([1, 1.0 / 2, 1.0 / 12], approximant.Numerator);
        AssertNear([1, -1.0 / 2, 1.0 / 12], approximant.Denominator);
        AssertNear(series[..3], PadeApproximant.Of(series, 2, 0).Numerator);
        Assert.Equal(1.0 / 6, PadeApproximant.Of([1, 1, 1.0 / 2, 1.0 / 6, 1.0 / 24], 0, 1).Evaluate(-5).Real, 12);
    }

    // The tangent's series stops at its pole π/2. From the same eleven coefficients the quotient is right to five digits at 2,
    // beyond the pole, where the sum of the series is thousands of times too far off.
    [Fact]
    public void Evaluate_GoesOnPastAPole()
    {
        double[] series = [0, 1, 0, 1.0 / 3, 0, 2.0 / 15, 0, 17.0 / 315, 0, 62.0 / 2835];
        var approximant = PadeApproximant.Of(series, 5, 4);
        var sum = series.Select((coefficient, power) => coefficient * Math.Pow(2, power)).Sum();

        Assert.Equal(Math.Tan(2), approximant.Evaluate(2).Real, 0.001);
        Assert.True(Math.Abs(sum - Math.Tan(2)) > 10);
        Assert.True((Complex.Tan(new(1, 2)) - approximant.Evaluate(new(1, 2))).Magnitude < 0.001);
    }

    // 1 + z² has no quotient of two lines with its first three powers.
    [Fact]
    public void Of_RefusesASeriesWithoutOne()
    {
        Assert.Throws<InvalidOperationException>(() => PadeApproximant.Of([1, 0, 1], 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PadeApproximant.Of([1, 1], 1, 1));
    }

    private static void AssertNear(double[] expected, IReadOnlyList<double> actual)
    {
        Assert.Equal(expected.Length, actual.Count);
        Assert.All(expected.Zip(actual), pair => Assert.Equal(pair.First, pair.Second, 13));
    }
}
