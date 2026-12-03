using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests.Concepts;

// The concept the model's rules are proved over (P1.1): a title, two families and two variations, and
// the authored Markdown beside this file that the document check requires. It is a test fixture, not
// a concept the repository teaches; P1.3 adds the slices' concepts.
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
}
