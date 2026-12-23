using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The compact dependent-type checker and greatest-fixed-point coinductive dual.
public sealed class DependentTypesTests
{
    [Fact]
    public void DependentTypesCheckPolymorphicIdentity()
    {
        var identity = new DependentLambda(
            "A",
            new Universe(0),
            new DependentLambda("x", new DependentVariable("A"), new DependentVariable("x")));
        var type = DependentTypeChecker.TypeOf(new Dictionary<string, DependentTerm>(), identity);

        Assert.Equal(
            new DependentPi(
                "A",
                new Universe(0),
                new DependentPi("x", new DependentVariable("A"), new DependentVariable("A"))),
            type);
    }

    [Fact]
    public void DependentTypesNormalizeApplicationAndRejectBadApplication()
    {
        var identity = new DependentLambda(
            "A",
            new Universe(0),
            new DependentLambda("x", new DependentVariable("A"), new DependentVariable("x")));
        var typeA = new DependentVariable("A");
        var applied = new DependentApply(
            new DependentApply(identity, typeA),
            new DependentVariable("x"));
        var context = new Dictionary<string, DependentTerm>
        {
            ["A"] = new Universe(0),
            ["x"] = typeA,
        };

        Assert.Equal(typeA, DependentTypeChecker.TypeOf(context, applied));
        Assert.Equal(new DependentVariable("x"), DependentTypeChecker.Normalize(applied));

        var bad = new DependentApply(identity, new DependentVariable("x"));
        Assert.Throws<InvalidOperationException>(() => DependentTypeChecker.TypeOf(context, bad));
    }
}
