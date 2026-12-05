using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The adversarial-search family's definition (ARCHITECTURE 21.7): its prose is beside this record,
// and its study order runs from the forward negamax search to the two backward and restricted
// configurations - the game graph valued in full, and the impartial game valued by nimbers.
internal sealed record AdversarialSearchFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.AdversarialSearch;

    public override string Title => "Adversarial search";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(AdversarialSearch), typeof(RetrogradeAnalysis), typeof(ImpartialGameValue)];
}
