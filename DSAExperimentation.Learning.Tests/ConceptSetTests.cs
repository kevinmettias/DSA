using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// ConceptSet reads the concept registry from the code (ARCHITECTURE 21.2): the sealed classes that
// derive from Concept, and the static Variation properties each declares. The probe concept is what
// each rule was first proved over; P1.3's slice concepts are read beside it.
public sealed partial class ConceptSetTests
{
    public static TheoryData<Type> ConceptTypes => new() { typeof(ProbeConcept) };

    public static TheoryData<Type> NonConceptTypes =>
        new()
        {
            typeof(Concept),
            typeof(ConceptSet),
            typeof(string),
        };

    [Fact]
    public void TypesIn_FindsTheProbeConcept() =>
        Assert.Contains(typeof(ProbeConcept), ConceptSet.TypesIn(typeof(ProbeConcept).Assembly));

    [Fact]
    public void TypesIn_OrdersTheConceptsByFullName()
    {
        var names = ConceptSet.TypesIn(typeof(ProbeConcept).Assembly)
            .Select(type => type.FullName ?? type.Name)
            .ToList();
        var sorted = names.OrderBy(name => name, StringComparer.Ordinal);

        Assert.Equal(sorted, names);
    }

    [Theory]
    [MemberData(nameof(ConceptTypes))]
    public void ConceptSet_IsConcept_AcceptsASealedConcept(Type type) => Assert.True(ConceptSet.IsConcept(type));

    [Theory]
    [MemberData(nameof(NonConceptTypes))]
    public void ConceptSet_IsConcept_RefusesEverythingElse(Type type) => Assert.False(ConceptSet.IsConcept(type));

    [Fact]
    public void InstanceOf_ReadsTheProbeConceptsTitleAndFamilies()
    {
        var concept = ConceptSet.InstanceOf(typeof(ProbeConcept));

        Assert.Equal("Probe concept", concept.Title);
        Assert.Equal([ConceptFamily.BoundaryMaintenance, ConceptFamily.EquivalenceRelations], concept.Families);
    }

    [Fact]
    public void InstanceOf_ATypeThatIsNotAConcept_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => ConceptSet.InstanceOf(typeof(string)));

    [Fact]
    public void VariationsOf_FindsEveryVariationDeclaredOnTheConcept() =>
        Assert.Equal(
            ["First variation", "Second variation"],
            ConceptSet.VariationsOf(typeof(ProbeConcept)).Select(variation => variation.Title));

    [Fact]
    public void SpecializationRecordsOf_FindsTheRecordDeclaredOnTheProbeConcept() =>
        Assert.Single(ConceptSet.SpecializationRecordsOf(typeof(ProbeConcept)));

    [Fact]
    public void SpecializationRecordsOf_AConceptThatDeclaresNone_IsEmpty() =>
        Assert.Empty(ConceptSet.SpecializationRecordsOf(typeof(SpecializedProbeConcept)));
}
