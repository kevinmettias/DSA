using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The frontier-exploration family's definition (ARCHITECTURE 21.7): its prose is beside this
// record, and its study order runs from the general exploration loop to the weighted search that
// fixes the priority frontier's key.
internal sealed record FrontierExplorationFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.FrontierExploration;

    public override string Title => "Frontier exploration";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(FrontierExploration), typeof(ShortestPathRelaxation)];
}
