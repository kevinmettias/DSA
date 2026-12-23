using DSAExperimentation.Domain.Mathematics.Algebra.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// S_3 characters are orthonormal and their dimensions match U17's Wedderburn blocks.
public sealed class StandardModelTests
{
    [Fact]
    public void StandardModel_CharactersMatchRepresentations()
    {
        Assert.True(StandardModel.CharactersAreOrthonormal());
        Assert.Equal(
            SymmetricGroupThreeAlgebra<PrimeField<ModuloSeven>>.WedderburnBlockDimensions,
            StandardModel.Irreps.Select(irrep => irrep.Dimension));
    }
}
