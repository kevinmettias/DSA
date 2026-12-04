using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The boundary-maintenance family's definition (ARCHITECTURE 21.7, P1.6): its prose is beside this
// record, and its study order runs from the general monotone search to the two specializations that
// fix its domain or its predicate.
internal sealed record BoundaryMaintenanceFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.BoundaryMaintenance;

    public override string Title => "Boundary maintenance";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(MonotoneBoundarySearch), typeof(LowerBoundSearch), typeof(AnswerSearch)];
}
