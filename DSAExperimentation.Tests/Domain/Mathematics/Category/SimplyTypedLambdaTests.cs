using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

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
}
