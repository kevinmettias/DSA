using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class MathematicalPhysicsTests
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

    [Fact]
    public void NoetherMomentMapAndStatisticalMechanics_Hold()
    {
        Assert.True(NoetherModels.AngularMomentumIsRotationInvariant(1.0, 2.0, 0.5, -0.25, 0.8));
        Assert.Equal(-1.25, NoetherModels.AngularMomentum(1.0, 2.0, 0.5, -0.25), 12);

        var partition = StatisticalMechanicsSpine.PartitionFromDensity([(0, 1), (1, 1)], Math.Log(2));
        Assert.Equal(1.5, partition, 9);
        Assert.Equal(-Math.Log(1.5), StatisticalMechanicsSpine.FreeEnergy(1.5, 1.0), 9);
    }
}
