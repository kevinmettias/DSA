using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class HeisenbergLieAlgebraTests
{
    [Fact]
    public void HeisenbergLieAlgebra_SatisfiesLieAxiomsAndCommutator()
    {
        Assert.True(HeisenbergLieAlgebra.SatisfiesLieAxioms());
        var commutator = HeisenbergLieAlgebra.Commutator(0, 1);
        Assert.Equal(0.0, commutator.Real, 12);
        Assert.Equal(1.0, commutator.Imaginary, 12);
    }
}
