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
}
