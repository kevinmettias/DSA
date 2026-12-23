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
        Assert.True(SubstructuralLogic.IsLinear(StructuralRules.Linear));
        Assert.False(StructuralRules.Ordered.Exchange);
    }

    [Fact]
    public void SequentCalculus_SeparatesStructuralRulesByResourceUse()
    {
        var a = new SubstructuralAtom("A");
        var b = new SubstructuralAtom("B");
        var tensorAA = new TensorFormula(a, a);
        var tensorAB = new TensorFormula(a, b);
        var tensorBA = new TensorFormula(b, a);
        var implication = new LollipopFormula(a, tensorAA);

        Assert.True(SubstructuralSequentCalculus.Derivable(StructuralRules.Linear, [a], a));
        Assert.False(SubstructuralSequentCalculus.Derivable(StructuralRules.Linear, [a, a], a));
        Assert.True(SubstructuralSequentCalculus.Derivable(StructuralRules.Affine, [a, a], a));
        Assert.False(SubstructuralSequentCalculus.Derivable(StructuralRules.Linear, [a], tensorAA));
        Assert.False(SubstructuralSequentCalculus.Derivable(StructuralRules.Affine, [a], tensorAA));
        Assert.True(SubstructuralSequentCalculus.Derivable(StructuralRules.Relevant, [a], tensorAA));
        Assert.True(SubstructuralSequentCalculus.Derivable(StructuralRules.Cartesian, [], implication));
        Assert.True(SubstructuralSequentCalculus.Derivable(StructuralRules.Linear, [tensorAB], tensorBA));
        Assert.False(SubstructuralSequentCalculus.Derivable(StructuralRules.Ordered, [tensorAB], tensorBA));
    }
}
