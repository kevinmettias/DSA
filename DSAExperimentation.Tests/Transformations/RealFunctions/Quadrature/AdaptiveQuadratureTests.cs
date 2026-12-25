using DSAExperimentation.Transformations.RealFunctions.Quadrature;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Quadrature;

public sealed class AdaptiveQuadratureTests
{
    public static TheoryData<string, double, double, double> Integrals => new()
    {
        { "arc", 0, 1, Math.PI },
        { "root", 0, 1, 2.0 / 3 },
        { "logarithm", 0, 1, -1 },
        { "corner", 0, 1, 0.29 },
        { "peak", -1, 1, 200 * Math.Atan(100) },
        { "bell", double.NegativeInfinity, double.PositiveInfinity, 1.7724538509055159 },
        { "bell", 0, double.PositiveInfinity, 0.8862269254527579 },
        { "bell", double.NegativeInfinity, 0, 0.8862269254527579 },
        { "arc", 0, double.PositiveInfinity, 2 * Math.PI },
    };

    [Theory]
    [MemberData(nameof(Integrals))]
    public void Integrate_ComesAsNearAsItSays(string name, double low, double high, double integral)
    {
        var estimate = AdaptiveQuadrature.Integrate(FunctionOf(name), low, high);

        Assert.True(estimate.HasConverged, $"{name}: {estimate}");
        Assert.InRange(estimate.Value, integral - estimate.Error - 1e-11, integral + estimate.Error + 1e-11);
        Assert.InRange(estimate.Error, 0, 1e-10 * Math.Max(1, integral));
    }

    // The looks gather at the peak: a thousandth of what panels of equal width would need.
    [Fact]
    public void Integrate_LooksWhereTheFunctionNeedsIt()
    {
        var places = new List<double>();
        AdaptiveQuadrature.Integrate(
            at =>
            {
                places.Add(at);
                return FunctionOf("peak")(at);
            },
            -1, 1);

        Assert.InRange(places.Count, 100, 2000);
        Assert.True(places.Count(place => Math.Abs(place) < 0.1) > places.Count / 2);
    }

    [Fact]
    public void Integrate_ByAnotherRuleGivesTheSame()
    {
        var estimate = AdaptiveQuadrature.Integrate(FunctionOf("arc"), 0, 1, default(SimpsonRule), 1e-8, 1e-8);

        Assert.True(estimate.HasConverged);
        Assert.Equal(Math.PI, estimate.Value, 8);
    }

    [Fact]
    public void Integrate_BackwardsChangesTheSignAndOverNothingIsNothing()
    {
        Assert.Equal(-Math.PI, AdaptiveQuadrature.Integrate(FunctionOf("arc"), 1, 0).Value, 12);
        Assert.Equal(new IntegralEstimate(0, 0, 0, HasConverged: true), AdaptiveQuadrature.Integrate(FunctionOf("arc"), 1, 1));
    }

    // 1/x has no integral from 0, and the error never becomes small.
    [Fact]
    public void Integrate_SaysWhenItDoesNotGetThere()
    {
        var estimate = AdaptiveQuadrature.Integrate(at => 1 / at, 0, 1, default(GaussKronrodRule), 1e-10, 1e-10, mostEvaluations: 3000);

        Assert.False(estimate.HasConverged);
        Assert.InRange(estimate.Evaluations, 2900, 3000);
        Assert.Throws<InvalidOperationException>(() => AdaptiveQuadrature.Integrate(at => 1 / at, -1, 1));
        Assert.Throws<ArgumentException>(() => AdaptiveQuadrature.Integrate(at => at, double.NaN, 1));
    }

    private static Func<double, double> FunctionOf(string name) => name switch
    {
        "arc" => at => 4 / (1 + (at * at)),
        "root" => Math.Sqrt,
        "logarithm" => Math.Log,
        "corner" => at => Math.Abs(at - 0.3),
        "peak" => at => 1 / ((at * at) + 1e-4),
        "bell" => at => Math.Exp(-at * at),
        _ => throw new ArgumentOutOfRangeException(nameof(name)),
    };

    // The first width is beyond the largest number, and half of the second is below the smallest.
    [Fact]
    public void Integrate_OverTheWidestAndTheNarrowestRange_IsTheWidthTimesTheHeight()
    {
        var wide = AdaptiveQuadrature.Integrate(_ => 1e-308, double.MinValue, double.MaxValue);
        var narrow = AdaptiveQuadrature.Integrate(_ => 1, double.Epsilon, 2 * double.Epsilon);

        Assert.True(wide.HasConverged);
        Assert.Equal(2 * (double.MaxValue * 1e-308), wide.Value, 1e-14);
        Assert.True(narrow.HasConverged);
        Assert.Equal(double.Epsilon, narrow.Value);
    }
}
