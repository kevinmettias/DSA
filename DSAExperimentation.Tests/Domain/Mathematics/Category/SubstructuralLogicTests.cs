using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The substructural rule spectrum and the greatest-fixed-point ordering witness.
public sealed class SubstructuralLogicTests
{
    [Fact]
    public void Spectrum_HasTheFourNamedRuleSets()
    {
        Assert.Equal(4, SubstructuralLogic.Spectrum.Count);
        Assert.True(SubstructuralLogic.IsCartesian(StructuralRules.Cartesian));
        Assert.False(SubstructuralLogic.IsCartesian(StructuralRules.Linear));
        Assert.True(StructuralRules.Affine.Weakening);
        Assert.False(StructuralRules.Affine.Contraction);
        Assert.Equal(StructuralRules.Linear, SubstructuralLogic.Spectrum[0]);
    }
}
