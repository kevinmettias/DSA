using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class HindleyMilnerTests
{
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
}
