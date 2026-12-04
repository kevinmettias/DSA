using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Tests.Concepts;

namespace DSAExperimentation.Learning.Tests;

// The rules a family definition must keep (ARCHITECTURE 21.7, P1.6): every family a concept declares
// has exactly one definition naming exactly that family's concepts once. The clean case is checked
// over the learning project's own definitions; the refusals are proved over fixture definitions, so a
// broken one never has to exist in the assembly to be proved caught.
public sealed partial class FamilyDefinitionRulesTests
{
    [Fact]
    public void Findings_TheLearningProjectsDefinitions_NameExactlyTheirConcepts() =>
        AssertNoFindings(FamilyDefinitionRules.Findings(FamilySet.All(), ConceptSet.TypesIn(typeof(Concept).Assembly)));

    [Fact]
    public void OrderFindings_TheFamilysConceptsOnce_IsClean() =>
        Assert.Empty(FamilyDefinitionRules.OrderFindings(new BoundaryFamily([typeof(ProbeConcept)]), [typeof(ProbeConcept)]));

    [Fact]
    public void OrderFindings_AConceptMissingFromItsFamilysOrder_IsReported() =>
        Assert.Contains(
            FamilyDefinitionRules.OrderFindings(new BoundaryFamily([]), [typeof(ProbeConcept)]),
            finding => finding.Contains("omits", StringComparison.Ordinal)
                && finding.Contains(nameof(ProbeConcept), StringComparison.Ordinal));

    [Fact]
    public void OrderFindings_AConceptOfAnotherFamilyInTheOrder_IsReported() =>
        Assert.Contains(
            FamilyDefinitionRules.OrderFindings(
                new BoundaryFamily([typeof(SpecializedProbeConcept)]),
                [typeof(ProbeConcept), typeof(SpecializedProbeConcept)]),
            finding => finding.Contains(nameof(SpecializedProbeConcept), StringComparison.Ordinal)
                && finding.Contains("does not declare", StringComparison.Ordinal));

    [Fact]
    public void OrderFindings_ADuplicateInTheOrder_IsReported() =>
        Assert.Contains(
            FamilyDefinitionRules.OrderFindings(
                new BoundaryFamily([typeof(ProbeConcept), typeof(ProbeConcept)]),
                [typeof(ProbeConcept)]),
            finding => finding.Contains("more than once", StringComparison.Ordinal));

    [Fact]
    public void Findings_AFamilyWithNoDefinition_IsReported() =>
        Assert.Contains(
            FamilyDefinitionRules.Findings([], [typeof(ProbeConcept)]),
            finding => finding.Contains(nameof(ConceptFamily.BoundaryMaintenance), StringComparison.Ordinal)
                && finding.Contains("no definition", StringComparison.Ordinal));

    [Fact]
    public void Findings_ASecondDefinitionForOneFamily_IsReported() =>
        Assert.Contains(
            FamilyDefinitionRules.Findings(
                [new BoundaryFamily([typeof(ProbeConcept)]), new BoundaryFamily([typeof(ProbeConcept)])],
                [typeof(ProbeConcept)]),
            finding => finding.Contains(nameof(ConceptFamily.BoundaryMaintenance), StringComparison.Ordinal)
                && finding.Contains("2 definitions", StringComparison.Ordinal));

    private static void AssertNoFindings(IEnumerable<string> findings)
    {
        var list = findings.ToList();
        var report = string.Join(Environment.NewLine, list);

        Assert.True(list.Count == 0, report);
    }

    // A definition over the probe concept's boundary family, with whatever order a refusal case needs.
    private sealed record BoundaryFamily(IReadOnlyList<Type> Order) : FamilyDefinition
    {
        public override ConceptFamily Family => ConceptFamily.BoundaryMaintenance;

        public override string Title => "Boundary maintenance";

        public override IReadOnlyList<Type> StudyOrder => Order;
    }
}
