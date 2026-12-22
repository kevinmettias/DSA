using DSAExperimentation.Domain.Mathematics.Algebra.Deformations;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Deformations;

// For F_7[ε]/(ε²), the center has dimension 2 (HH^0), derivations are 1-dimensional (d(ε)=bε),
// inner derivations are 0-dimensional, so the tangent dimension HH^1 is 1. The scaled product
// φ = μ gives μ + tφ = (1+t)μ, which is associative to first order in t.
public sealed class HochschildTests
{
    private static readonly long[][][] Dual = DualNumbersAlgebra<ModuloSeven>.StructureConstants;

    [Fact]
    public void DualNumbers_HaveKnownCenterAndTangentDimension()
    {
        Assert.Equal(2, HochschildCohomology.CenterDimension<ModuloSeven>(Dual));
        Assert.Equal(1, HochschildCohomology.DerivationDimension<ModuloSeven>(Dual));
        Assert.Equal(0, HochschildCohomology.InnerDerivationDimension<ModuloSeven>(Dual));
        Assert.Equal(1, HochschildCohomology.TangentDimension<ModuloSeven>(Dual));
    }

    [Fact]
    public void ScaledProduct_IsFirstOrderAssociative()
    {
        Assert.True(HochschildCohomology.IsFirstOrderAssociative<ModuloSeven>(Dual, Dual));
        var nonAssociative = new long[2][][]
        {
            new[] { new long[] { 1, 0 }, new long[] { 0, 0 } },
            new[] { new long[] { 0, 1 }, new long[] { 1, 0 } },
        };
        Assert.False(HochschildCohomology.IsFirstOrderAssociative<ModuloSeven>(Dual, nonAssociative));
    }
}
