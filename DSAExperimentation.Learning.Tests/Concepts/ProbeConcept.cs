using DSAExperimentation.Learning.Model;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Learning.Tests.Concepts;

// The concept the model's rules are proved over (P1.1, P1.4-W1): a title, two families, two
// variations and a specialization record declared on it, with the authored Markdown beside this file
// that the document check requires. It is a test fixture, not a concept the repository teaches;
// P1.3's slice concepts and P1.4-W2's two concepts are the production ones.
internal sealed record ProbeConcept : Concept
{
    public override string Title => "Probe concept";

    public override IReadOnlyList<ConceptFamily> Families =>
        [ConceptFamily.BoundaryMaintenance, ConceptFamily.EquivalenceRelations];

    public static Variation FirstVariation { get; } = new()
    {
        Concept = typeof(ProbeConcept),
        Title = "First variation",
        Change = "the sequence is read rather than computed",
    };

    public static Variation SecondVariation { get; } = new()
    {
        Concept = typeof(ProbeConcept),
        Title = "Second variation",
        Change = "the feasibility test is itself an algorithm",
    };

    // The record P1.4-W1's rules are proved over: it pairs with the heading in
    // SpecializedProbeConcept.md, and its evidence is the test class that reads them.
    public static SpecializationRecord ProbeSpecialization { get; } = new(
        RelationshipEnd.Concept(typeof(ProbeConcept)),
        RelationshipEnd.Concept(typeof(SpecializedProbeConcept)),
        new SpecializationImplementations(
            [RelationshipEnd.LibraryType(typeof(Reduce))],
            [RelationshipEnd.LibraryType(typeof(CheckedFold))]),
        typeof(SpecializationRecordTests),
        SpecializationKind.Refinement);
}
