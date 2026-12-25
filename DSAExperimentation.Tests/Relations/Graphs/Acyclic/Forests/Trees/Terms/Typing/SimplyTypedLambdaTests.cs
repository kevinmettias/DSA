using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;

// The simply-typed lambda calculus: typing, beta normalization and capture-avoiding substitution.
public sealed class SimplyTypedLambdaTests
{
    [Fact]
    public void Infer_TypesIdentityAndRejectsIllTypedApplication()
    {
        var typeA = new BaseType("A");
        var typeB = new BaseType("B");
        var identity = new Abstraction("x", typeA, new Variable("x"));

        Assert.Equal(
            new FunctionType(typeA, typeA),
            SimplyTypedLambda.Infer(new Dictionary<string, SimpleType>(), identity));

        var applied = new Application(identity, new Variable("a"));
        Assert.Equal(
            typeA,
            SimplyTypedLambda.Infer(new Dictionary<string, SimpleType> { ["a"] = typeA }, applied));
        Assert.Null(SimplyTypedLambda.Infer(new Dictionary<string, SimpleType> { ["a"] = typeB }, applied));
    }

    [Fact]
    public void Normalize_RenamesACapturedBoundVariable()
    {
        var typeA = new BaseType("A");
        var typeB = new BaseType("B");
        var outer = new Abstraction(
            "x",
            typeA,
            new Abstraction("y", typeB, new Variable("x")));
        var applied = new Application(outer, new Variable("y"));
        var normalized = SimplyTypedLambda.Normalize(applied);

        var abstraction = Assert.IsType<Abstraction>(normalized);
        Assert.NotEqual("y", abstraction.Parameter);
        Assert.Equal(new Variable("y"), abstraction.Body);
    }

    // (λx1.λx.x) x drops its argument, so the free x may not end up in the body and the inner function stays
    // the identity. Renaming the bound x must not pick x1, the variable being replaced.
    [Fact]
    public void Step_RenamingABoundVariable_AvoidsTheVariableBeingReplaced()
    {
        var first = new BaseType("A");
        var second = new BaseType("B");
        var term = new Application(
            new Abstraction("x1", first, new Abstraction("x", second, new Variable("x"))),
            new Variable("x"));
        var context = new Dictionary<string, SimpleType> { ["x"] = first };

        var reduced = Assert.IsType<Abstraction>(SimplyTypedLambda.Step(term));

        Assert.Equal(new Variable(reduced.Parameter), reduced.Body);
        Assert.Equal(SimplyTypedLambda.Infer(context, term), SimplyTypedLambda.Infer(context, reduced));
    }

    // (λx.xx)(λx.xx) reduces to itself, so it has a step at every point and no normal form.
    [Fact]
    public void Normalize_ATermThatReducesToItself_IsNotCalledNormal()
    {
        var half = new Abstraction("x", new BaseType("A"), new Application(new Variable("x"), new Variable("x")));

        Assert.Throws<InvalidOperationException>(() => SimplyTypedLambda.Normalize(new Application(half, half)));
    }
}
