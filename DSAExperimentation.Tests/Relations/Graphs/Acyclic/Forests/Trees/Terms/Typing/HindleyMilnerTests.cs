using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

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

    // x stays one type in the body of its own lambda, so y's domain and codomain are x's: (a -> b) -> (a -> b).
    [Fact]
    public void Infer_ALetOverALambdaBoundVariable_KeepsThatVariablesTypeShared()
    {
        var expansion = new HmLambda("z", new HmApply(new HmVar("x"), new HmVar("z")));
        var inferred = Assert.IsType<HmFunction>(
            HindleyMilner.Infer(new HmLambda("x", new HmLet("y", expansion, new HmVar("y")))));

        Assert.IsType<HmFunction>(inferred.From);
        Assert.Equal(inferred.From, inferred.To);
    }

    // y takes both a one-argument and a two-argument function here. That needs a polymorphic x, and a lambda-bound x is not.
    [Fact]
    public void Infer_ALetOverALambdaBoundVariableUsedAtTwoTypes_IsRejected()
    {
        var expansion = new HmLambda("z", new HmApply(new HmVar("x"), new HmVar("z")));
        var identity = new HmLambda("a", new HmVar("a"));
        var constant = new HmLambda("a", new HmLambda("b", new HmVar("a")));
        var pair = new HmLambda("k", new HmApply(
            new HmApply(new HmVar("k"), new HmApply(new HmVar("y"), identity)),
            new HmApply(new HmVar("y"), constant)));

        Assert.Throws<InvalidOperationException>(() =>
            HindleyMilner.Infer(new HmLambda("x", new HmLet("y", expansion, pair))));
    }
}
