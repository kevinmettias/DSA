using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests.Concepts;

// The second concept the specialization record's rules are proved over (P1.4-W1): its document
// carries the heading the probe record pairs with, so the check's two directions have a document on
// each side. It is a test fixture, not a concept the repository teaches.
internal sealed record SpecializedProbeConcept : Concept
{
    public override string Title => "Specialized probe concept";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.RecursiveDecomposition];
}
