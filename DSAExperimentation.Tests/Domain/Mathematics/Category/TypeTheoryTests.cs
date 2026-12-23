using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The lambda cube, Hindley-Milner inference with let-polymorphism, and parametricity.
public sealed class TypeTheoryTests
{
    [Fact]
    public void LambdaCube_HasEightVerticesAndKnownPresets()
    {
        Assert.Equal(8, LambdaCube.All.Count);
        Assert.Contains(LambdaCube.SystemF, LambdaCube.All);
        Assert.Contains(LambdaCube.CalculusOfConstructions, LambdaCube.All);
        Assert.NotEqual(LambdaCube.SimplyTyped, LambdaCube.SystemF);
    }

    [Fact]
    public void HindleyMilner_InfersIdentityRejectsSelfApplicationAndHandlesLetPolymorphism()
    {
        var identity = HindleyMilner.Infer(new HmLambda("x", new HmVar("x")));
        var function = Assert.IsType<HmFunction>(identity);
        Assert.Equal(function.From, function.To);

        Assert.Throws<InvalidOperationException>(() =>
            HindleyMilner.Infer(new HmLambda("x", new HmApply(new HmVar("x"), new HmVar("x")))));

        var letPolymorphic = HindleyMilner.Infer(
            new HmLet("id", new HmLambda("x", new HmVar("x")),
                new HmApply(new HmVar("id"), new HmVar("id"))));
        Assert.IsType<HmFunction>(letPolymorphic);
    }

    [Fact]
    public void Parametricity_OnlyIdentityPreservesEveryRelation()
    {
        Assert.True(Parametricity.PreservesAllRelations(x => x, 2));
        Assert.False(Parametricity.PreservesAllRelations(x => 1 - x, 2));
    }
}
