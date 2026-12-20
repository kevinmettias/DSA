using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// A specialization record's kind is stated once in code and corroborated by the concept graph
// (ARCHITECTURE 21.4): every record names one of the five semantics, and the curated relationships
// hold the same pair with the same meaning, so a refinement cannot pass for a representation, a
// composition, a reduction, or an alternative implementation.
public sealed partial class SpecializationSemanticsTests
{
    [Fact]
    public void EveryKind_HasItsOwnWords() =>
        Assert.Equal(
            [
                "refinement",
                "representation",
                "composition",
                "reduction",
                "alternative implementation",
            ],
            Enum.GetValues<SpecializationKind>().Select(SpecializationKindText.Of));

    [Fact]
    public void EverySpecializationRecord_HasAKindTheConceptGraphCorroborates()
    {
        var findings = Records()
            .Where(record => !Corroborated(record))
            .Select(record => $"{record.From.Identity} to {record.To.Identity} is a {SpecializationKindText.Of(record.Kind)} without a matching curated relationship.")
            .ToList();

        AssertNoFindings(findings);
    }

    [Fact]
    public void EveryConceptSpecializationRelationship_HasASpecializationRecord()
    {
        var records = Records();
        var findings = CuratedRelationships.All
            .Where(relationship => relationship.From.Kind == RelationshipEndKind.Concept
                && relationship.To.Kind == RelationshipEndKind.Concept
                && relationship.Kind is RelationshipKind.Refines or RelationshipKind.Represents
                    or RelationshipKind.Composes or RelationshipKind.ReducesTo or RelationshipKind.AlternativeTo)
            .Where(relationship => !records.Any(record => Matches(record, relationship)))
            .Select(relationship => $"{relationship.From.Identity} {relationship.Kind} {relationship.To.Identity} has no specialization record.")
            .ToList();

        AssertNoFindings(findings);
    }

    private static bool Matches(SpecializationRecord record, Relationship relationship) => relationship.Kind switch
    {
        RelationshipKind.Refines => record.Kind == SpecializationKind.Refinement
            && record.From.Type == relationship.To.Type && record.To.Type == relationship.From.Type,
        RelationshipKind.Represents => record.Kind == SpecializationKind.Representation
            && record.From.Type == relationship.To.Type && record.To.Type == relationship.From.Type,
        RelationshipKind.Composes => record.Kind == SpecializationKind.Composition
            && record.From.Type == relationship.To.Type && record.To.Type == relationship.From.Type,
        RelationshipKind.ReducesTo => record.Kind == SpecializationKind.Reduction
            && record.From.Type == relationship.From.Type && record.To.Type == relationship.To.Type,
        RelationshipKind.AlternativeTo => record.Kind == SpecializationKind.AlternativeImplementation
            && ((record.From.Type == relationship.From.Type && record.To.Type == relationship.To.Type)
                || (record.From.Type == relationship.To.Type && record.To.Type == relationship.From.Type)),
        _ => false,
    };

    private static IReadOnlyList<SpecializationRecord> Records() =>
        [.. ConceptSet.TypesIn(typeof(Concept).Assembly).SelectMany(ConceptSet.SpecializationRecordsOf)];

    private static bool Corroborated(SpecializationRecord record) => record.Kind switch
    {
        SpecializationKind.Refinement => Pair(RelationshipKind.Refines, record.To.Type, record.From.Type),
        SpecializationKind.Representation => Pair(RelationshipKind.Represents, record.To.Type, record.From.Type),
        SpecializationKind.Composition => Pair(RelationshipKind.Composes, record.To.Type, record.From.Type),
        SpecializationKind.Reduction => Pair(RelationshipKind.ReducesTo, record.From.Type, record.To.Type),
        SpecializationKind.AlternativeImplementation =>
            Pair(RelationshipKind.AlternativeTo, record.From.Type, record.To.Type)
            || Pair(RelationshipKind.AlternativeTo, record.To.Type, record.From.Type),
        _ => false,
    };

    private static bool Pair(RelationshipKind kind, Type from, Type to) =>
        CuratedRelationships.All.Any(relationship =>
            relationship.Kind == kind
            && relationship.From.Kind == RelationshipEndKind.Concept
            && relationship.To.Kind == RelationshipEndKind.Concept
            && relationship.From.Type == from
            && relationship.To.Type == to);

    private static void AssertNoFindings(IReadOnlyCollection<string> findings)
    {
        var report = string.Join(Environment.NewLine, findings);

        Assert.True(findings.Count == 0, report);
    }
}
