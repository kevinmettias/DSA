using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DescriptionLogicTests
{
    [Fact]
    public void DescriptionLogic_TableauDecidesSatisfiabilityAndSubsumption()
    {
        var a = new AtomicConcept("A");
        var b = new AtomicConcept("B");
        var existsA = new ExistsConcept("r", a);
        var forallNotA = new ForallConcept("r", new NotConcept(a));
        var top = new TopConcept();
        var bottom = new BottomConcept();

        Assert.True(DescriptionLogic.IsSatisfiable(new ExistsConcept("r", top)));
        Assert.False(DescriptionLogic.IsSatisfiable(new AndConcept(existsA, forallNotA)));
        Assert.True(DescriptionLogic.IsSatisfiable(new AndConcept(new ForallConcept("r", a), existsA)));
        Assert.True(DescriptionLogic.Subsumes(new AndConcept(a, b), a));
        Assert.True(DescriptionLogic.Subsumes(a, new OrConcept(a, b)));
        Assert.False(DescriptionLogic.Subsumes(new OrConcept(a, b), a));
        Assert.False(DescriptionLogic.IsSatisfiable(bottom));
    }
}
