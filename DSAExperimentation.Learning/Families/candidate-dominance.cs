using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The candidate-dominance family's definition (ARCHITECTURE 21.7): its prose is beside this record,
// and its study order names its one concept.
internal sealed record CandidateDominanceFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.CandidateDominance;

    public override string Title => "Candidate dominance";

    public override IReadOnlyList<Type> StudyOrder => [typeof(CandidateDominance)];
}
