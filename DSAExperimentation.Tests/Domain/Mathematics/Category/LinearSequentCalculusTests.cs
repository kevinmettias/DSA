using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The substructural rule spectrum and the greatest-fixed-point ordering witness.
public sealed class LinearSequentCalculusTests
{
    [Fact]
    public void SequentCalculus_SeparatesStructuralRulesByResourceUse()
    {
        var a = new LinearAtom("A");
        var b = new LinearAtom("B");
        var tensorAA = new TensorFormula(a, a);
        var tensorAB = new TensorFormula(a, b);
        var tensorBA = new TensorFormula(b, a);
        var implication = new LollipopFormula(a, tensorAA);

        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Linear, [a], a));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Linear, [a, a], a));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Affine, [a, a], a));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Linear, [a], tensorAA));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Affine, [a], tensorAA));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Relevant, [a], tensorAA));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Cartesian, [], implication));
        Assert.True(LinearSequentCalculus.Derivable(StructuralRules.Linear, [tensorAB], tensorBA));
        Assert.False(LinearSequentCalculus.Derivable(StructuralRules.Ordered, [tensorAB], tensorBA));
    }
}
