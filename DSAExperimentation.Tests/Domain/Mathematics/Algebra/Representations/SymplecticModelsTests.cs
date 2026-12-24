using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SymplecticModelsTests
{
    [Fact]
    public void SymplecticFlowAndPoissonBracket_Hold()
    {
        var form = SymplecticModels.CanonicalForm;
        Assert.True(SymplecticModels.IsClosedNondegenerate(form));
        Assert.Equal(1.0, SymplecticModels.FlowDeterminant(0.7, 2.0), 9);
        Assert.Equal(1.0, SymplecticModels.PoissonBracket((q, _) => q, (_, p) => p, 0.5, 0.3), 5);

        var bracketQ = SymplecticModels.PoissonBracket((x, _) => x, (_, y) => y, 0.5, 0.3);
        Assert.InRange(bracketQ, 0.99999, 1.00001);
        Assert.Equal(1.125, SymplecticModels.LegendreHamiltonian(v => v * v / 2, 1.5), 2);
    }

    // H(p) = p^2/2 for L = v^2/2, and (3/4) p^(4/3) for L = v^4/4, at any size of p.
    [Theory]
    [InlineData(10)]
    [InlineData(-10)]
    [InlineData(5000)]
    public void LegendreHamiltonian_IsNotLimitedToSmallVelocities(double momentum)
    {
        var quadratic = momentum * momentum / 2;
        var quartic = 0.75 * Math.Pow(Math.Abs(momentum), 4.0 / 3.0);

        Assert.Equal(1, SymplecticModels.LegendreHamiltonian(v => v * v / 2, momentum) / quadratic, 12);
        Assert.Equal(1, SymplecticModels.LegendreHamiltonian(v => v * v * v * v / 4, momentum) / quartic, 12);
    }

    // The free relativistic particle, L = -sqrt(1 - v^2) for |v| < 1, has H = sqrt(1 + p^2); L is
    // undefined outside that interval. For L = |v| the supremum is 0 when |p| <= 1 and infinite beyond.
    [Fact]
    public void LegendreHamiltonian_RespectsTheDomainAndReportsAnUnboundedSupremum()
    {
        Assert.Equal(1.25, SymplecticModels.LegendreHamiltonian(v => -Math.Sqrt(1 - (v * v)), 0.75), 12);
        Assert.Equal(100.5, SymplecticModels.LegendreHamiltonian(v => (v - 100) * (v - 100) / 2, 1), 9);
        Assert.Equal(0, SymplecticModels.LegendreHamiltonian(Math.Abs, 0.5), 12);
        Assert.Equal(double.PositiveInfinity, SymplecticModels.LegendreHamiltonian(Math.Abs, 2));
    }
}
