using DSAExperimentation.Transformations.RealFunctions.Quadrature;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Quadrature;

public sealed class PanelQuadratureTests
{
    // Twice as many panels divide the error by 2 to the power of the degree and one more.
    [Fact]
    public void Integrate_GainsWithThePanelsWhatTheDegreePromises()
    {
        Assert.Equal(4, RatioOf(default(TrapezoidRule), 16), 1);
        Assert.Equal(16, RatioOf(default(SimpsonRule), 8), 0);
        Assert.Equal(64, RatioOf(new GaussLegendreRule(3), 4), 0);

        static double RatioOf<TRule>(TRule rule, int panels)
            where TRule : struct, IQuadratureRule =>
            (PanelQuadrature.Integrate(Math.Exp, 0, 1, rule, panels) - (Math.E - 1)) / (PanelQuadrature.Integrate(Math.Exp, 0, 1, rule, 2 * panels) - (Math.E - 1));
    }

    // Over a whole period the trapezoid's errors cancel: 2π I₀(1) from sixteen looks.
    [Fact]
    public void Integrate_ByTrapezoidsIsBestOverAPeriod() =>
        Assert.Equal(2 * Math.PI * 1.2660658777520084, PanelQuadrature.Integrate(at => Math.Exp(Math.Cos(at)), 0, 2 * Math.PI, default(TrapezoidRule), 16), 13);

    [Fact]
    public void Integrate_BackwardsChangesTheSign() =>
        Assert.Equal(-9, PanelQuadrature.Integrate(at => at * at, 3, 0, default(SimpsonRule)), 12);

    // The whole range may be wider than the largest number while a panel of it is not. A constant's integral is its value
    // times the width, however the panels are cut.
    [Fact]
    public void Integrate_OverARangeWiderThanTheLargestNumber_IsNotLost()
    {
        var expected = 2 * (1e-300 * double.MaxValue);

        Assert.All(
            new[] { 1, 2, 5 },
            panels => Assert.Equal(
                expected,
                PanelQuadrature.Integrate(_ => 1e-300, -double.MaxValue, double.MaxValue, default(TrapezoidRule), panels),
                expected * 1e-12));
    }
}
