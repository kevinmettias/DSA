using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The substructural rule spectrum and the greatest-fixed-point ordering witness.
public sealed class StructuralRuleSpectrumTests
{
    [Fact]
    public void Spectrum_HasTheFourNamedRuleSets()
    {
        Assert.Equal(4, StructuralRuleSpectrum.Spectrum.Count);
        Assert.True(StructuralRuleSpectrum.IsCartesian(StructuralRules.Cartesian));
        Assert.False(StructuralRuleSpectrum.IsCartesian(StructuralRules.Linear));
        Assert.True(StructuralRules.Affine.Weakening);
        Assert.False(StructuralRules.Affine.Contraction);
        Assert.Equal(StructuralRules.Linear, StructuralRuleSpectrum.Spectrum[0]);
        Assert.True(StructuralRuleSpectrum.IsLinear(StructuralRules.Linear));
        Assert.False(StructuralRules.Ordered.Exchange);
    }
}
