using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The dependency-evaluation family's definition (ARCHITECTURE 21.7, P1.6): its prose is beside this
// record, and its study order runs from the fold that tolerates cycles to the one that trusts
// acyclicity and keeps only the shared-result memo, and then to the one that keeps its results while
// the graph changes.
internal sealed record DependencyEvaluationFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.DependencyEvaluation;

    public override string Title => "Dependency evaluation";

    public override IReadOnlyList<Type> StudyOrder => [typeof(GraphFold), typeof(DagFold), typeof(MaintainedFold)];
}
