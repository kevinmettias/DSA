using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The state-space-optimization family's curation (ARCHITECTURE 21.4): the family's two reductions of
// one optimization are alternatives - a state's optimum from its sub-states' optima by a memoized
// recurrence, or the same optimum as a least cost over the state graph by a weighted frontier search
// - so a caller weighs them. The recurrence's evaluation is also composed of the DAG fold's: a
// memoized recurrence is a fold over its subproblem DAG, as the engine's own file states, though the
// fold engine's static topology witness cannot carry the call's input, so the two share a concept
// and not code. The source is the recurrence engine the first states.
internal static class StateSpaceOptimizationRelationships
{
    private const string MemoizerSource =
        "DSAExperimentation/Algorithms/Search/DynamicProgramming/Memoizer.cs";

    private const string BranchAndBoundSource =
        "DSAExperimentation/Algorithms/Search/BranchAndBound/BranchAndBound.cs";

    internal static IReadOnlyList<Relationship> All { get; } =
    [
        Relationship.AlternativeTo(typeof(MemoizedRecurrence), typeof(ShortestPathRelaxation), MemoizerSource),
        Relationship.AlternativeTo(typeof(MemoizedRecurrence), typeof(BoundedOptimization), BranchAndBoundSource),

        // The review's dependency-evaluation view: each state's result is folded from its sub-states',
        // over a dependency DAG discovered at runtime, so the recurrence's computation is composed of
        // the DAG fold's.
        Relationship.Composes(typeof(MemoizedRecurrence), typeof(DagFold), MemoizerSource),
    ];
}
