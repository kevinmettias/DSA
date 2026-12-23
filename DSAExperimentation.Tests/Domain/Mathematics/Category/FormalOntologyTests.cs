using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class FormalOntologyTests
{
    [Fact]
    public void FormalConceptLattice_ClosesObjectsAndAttributes()
    {
        var context = new FormalContext(3, 3, [0b011, 0b110, 0b111]);
        var concepts = context.Concepts();

        Assert.Equal(4, concepts.Count);
        Assert.Contains(concepts, concept => concept.Extent == 0b100 && concept.Intent == 0b111);
        Assert.Contains(concepts, concept => concept.Extent == 0b111 && concept.Intent == 0b010);
        Assert.Equal(context.Close(0b101), context.Close(context.Close(0b101)));
    }

    [Fact]
    public void Mereology_ChecksStrictPartOverlapAndAtoms()
    {
        // atom0 is a proper part of 1, and 1 is a proper part of 2; atom0 is also part of 2.
        bool[][] properPart =
        [
            [false, true, true],
            [false, false, true],
            [false, false, false],
        ];

        Assert.True(Mereology.IsStrictPartialOrder(properPart));
        Assert.True(Mereology.Overlaps(1, 2, properPart));
        Assert.True(Mereology.IsAtom(0, properPart));
        Assert.False(Mereology.IsAtom(1, properPart));

        bool[][] cyclic =
        [
            [true, false],
            [false, false],
        ];
        Assert.False(Mereology.IsStrictPartialOrder(cyclic));
    }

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
