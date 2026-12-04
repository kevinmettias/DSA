using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// Discovery of the family definitions (ARCHITECTURE 21.2, P1.6): a definition is a sealed record
// deriving from FamilyDefinition, found by reflection. All() reads only the learning project's own
// assembly, so the fixture defined here never joins the production set.
public sealed partial class FamilySetTests
{
    [Fact]
    public void All_FindsEachFamilyWithAConcept()
    {
        var familiesWithConcepts = ConceptSet.TypesIn(typeof(Concept).Assembly)
            .SelectMany(type => ConceptSet.InstanceOf(type).Families)
            .Distinct();
        var defined = FamilySet.All().Select(definition => definition.Family).ToList();

        Assert.All(familiesWithConcepts, family => Assert.Contains(family, defined));
    }

    [Fact]
    public void DefinitionsIn_FindsOnlyDefinitions()
    {
        var definitions = FamilySet.DefinitionsIn(typeof(FamilyDefinition).Assembly);

        Assert.Equal(FamilySet.All().Count, definitions.Count);
        Assert.All(definitions, definition => Assert.True(FamilySet.IsDefinition(definition.GetType())));
    }

    [Fact]
    public void IsDefinition_AcceptsADefinitionAndRefusesEverythingElse()
    {
        Assert.True(FamilySet.IsDefinition(typeof(ProbeFamily)));
        Assert.False(FamilySet.IsDefinition(typeof(FamilyDefinition)));
        Assert.False(FamilySet.IsDefinition(typeof(string)));
    }

    [Fact]
    public void InstanceOf_ReadsTheDefinitionsFamilyAndTitle()
    {
        var definition = FamilySet.InstanceOf(typeof(ProbeFamily));

        Assert.Equal(ConceptFamily.BoundaryMaintenance, definition.Family);
        Assert.Equal("Probe family", definition.Title);
    }

    [Fact]
    public void InstanceOf_ATypeThatIsNotADefinition_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => FamilySet.InstanceOf(typeof(string)));

    private sealed record ProbeFamily : FamilyDefinition
    {
        public override ConceptFamily Family => ConceptFamily.BoundaryMaintenance;

        public override string Title => "Probe family";

        public override IReadOnlyList<Type> StudyOrder => [];
    }
}
