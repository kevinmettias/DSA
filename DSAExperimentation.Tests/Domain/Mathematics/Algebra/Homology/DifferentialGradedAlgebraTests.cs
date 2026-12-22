using DSAExperimentation.Algorithms.LinearAlgebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Tests.Algorithms.LinearAlgebra.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology;

// The exterior dg-algebra on two generators over F_7 has d(e1)=d(e2)=1 and d(e1∧e2)=e2-e1,
// so d^2=0, e1*e2=f and e2*e1=-f. Over Z/12, Tor_1(Z/8,Z/12)=Z/4 and Ext^1=Z/3; a projective
// lift of residue 5 modulo 6 is 5.
public sealed class DifferentialGradedAlgebraTests
{
    private static readonly ExteriorDgAlgebra2<PrimeField<ModuloSeven>> Algebra = new();

    [Fact]
    public void ExteriorDgAlgebra_SatisfiesDifferentialLawAndProduct()
    {
        IDifferentialGradedAlgebra<PrimeField<ModuloSeven>> contract = Algebra;
        Assert.True(DerivedFunctors.SquaresToZero(contract));

        var e1 = new long[] { 1, 0 };
        var e2 = new long[] { 0, 1 };
        var product = Algebra.Multiply(1, e1, 1, e2);
        var reverse = Algebra.Multiply(1, e2, 1, e1);

        Assert.Equal([1L], product);
        Assert.Equal([6L], reverse);
    }

    [Fact]
    public void TorAndExt_MatchCyclicGroupKnownValues()
    {
        Assert.Equal(4, DerivedFunctors.Tor1<ModuloTwelve>(8));
        Assert.Equal(3, DerivedFunctors.Ext1<ModuloTwelve>(8));
    }

    [Fact]
    public void ProjectiveCover_LiftsResidue()
    {
        Assert.True(DerivedFunctors.TryLiftProjective(6, 5, out var lift));
        Assert.Equal(5, lift % 6);
        Assert.True(DerivedFunctors.TryLiftProjective(6, -1, out var negative));
        Assert.Equal(5, negative % 6);
        Assert.False(DerivedFunctors.TryLiftProjective(0, 1, out _));
    }
}
