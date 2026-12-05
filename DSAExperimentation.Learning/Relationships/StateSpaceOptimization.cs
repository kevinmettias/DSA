using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The state-space-optimization family's curation (ARCHITECTURE 21.4): the family's two reductions of
// one optimization are alternatives - a state's optimum from its sub-states' optima by a memoized
// recurrence, or the same optimum as a least cost over the state graph by a weighted frontier search
// - so a caller weighs them. The source is the recurrence engine the first states.
internal static class StateSpaceOptimizationRelationships
{
    private const string MemoizerSource =
        "DSAExperimentation/Algorithms/DynamicProgramming/Memoizer.cs";

    private const string BranchAndBoundSource =
        "DSAExperimentation/Algorithms/BranchAndBound/BranchAndBound.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.AlternativeTo(typeof(MemoizedRecurrence), typeof(ShortestPathRelaxation), MemoizerSource),
        Relationship.AlternativeTo(typeof(MemoizedRecurrence), typeof(BoundedOptimization), BranchAndBoundSource),
    ];
}
