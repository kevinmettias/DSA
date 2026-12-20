using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Relationships;

// The state-space-optimization family's curation (ARCHITECTURE 21.4): the family's two reductions of
// one optimization are alternatives - a state's optimum from its sub-states' optima by a memoized
// recurrence, or the same optimum as a least cost over the state graph by a weighted frontier search
// - so a caller weighs them. The recurrence also represents DAG dependency evaluation: mathematically
// a memoized recurrence evaluates a dependency DAG once per state, though Memoizer implements its own
// recurrence interpreter and memo storage rather than composing DagFold. The source is the recurrence
// engine the first states.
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

        // The review's dependency-evaluation view: each state's result is a function of its sub-states'
        // results over a dependency DAG, so a memoized recurrence presents DAG dependency evaluation
        // without the implementations sharing code.
        Relationship.Represents(typeof(MemoizedRecurrence), typeof(DagFold), MemoizerSource),
    ];
}
