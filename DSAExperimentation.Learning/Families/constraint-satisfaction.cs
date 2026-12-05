using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The constraint-satisfaction family's definition (ARCHITECTURE 21.7): its prose is beside this
// record, and its study order runs from the general backtracking search to its exact-cover
// specialization, then to the rule a completed run is checked against.
internal sealed record ConstraintSatisfactionFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.ConstraintSatisfaction;

    public override string Title => "Constraint satisfaction";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(BacktrackingSearch), typeof(ExactCoverSearch), typeof(ConstraintRule)];
}
