using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests.Concepts;

// The concept the page writer's authored-section rule is proved over (P1.5-W1): its document carries
// some of the twelve sections and omits others, so "not written yet" is proved without a slice
// concept lacking prose. It is a test fixture, not a concept the repository teaches.
internal sealed record PageFixtureConcept : Concept
{
    public override string Title => "Page fixture concept";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.RecursiveDecomposition];
}
