using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The state-space-optimization family's definition (ARCHITECTURE 21.7): its prose is beside this
// record, and its study order runs from the memoized recurrence to the weighted frontier search that
// is the same optimization seen as a shortest path, then to the bounded search that prunes with an
// admissible estimate. The family shares ShortestPathRelaxation with the frontier-exploration family,
// the overlap ARCHITECTURE 21.4 states by name.
internal sealed record StateSpaceOptimizationFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.StateSpaceOptimization;

    public override string Title => "State-space optimization";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(MemoizedRecurrence), typeof(ShortestPathRelaxation), typeof(BoundedOptimization)];
}
