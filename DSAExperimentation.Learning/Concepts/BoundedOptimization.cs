using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// The state-space-optimization family's search-based concept (ARCHITECTURE 21.4, the review's
// state-space optimization): an optimum over a finite space of partial-or-complete states, found by
// a best-bound-first search that discards every partial state whose admissible lower bound cannot
// beat the best complete solution found so far. The library states it as BranchAndBound over its
// steps; whether the incumbent starts from the objective type's maximum or from a caller's complete
// solution is the variation.
internal sealed record BoundedOptimization : Concept
{
    public override string Title => "Bounded optimization";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StateSpaceOptimization];

    // No seed: the incumbent starts at the objective type's maximum, so pruning begins only once the
    // search has reached its first complete state.
    public static Variation FirstCompletionSetsTheIncumbent { get; } = new()
    {
        Concept = typeof(BoundedOptimization),
        Title = "First completion sets the incumbent",
        Change = "the incumbent starts at the objective type's maximum and the first complete state reached becomes the bound",
    };

    // A caller's complete solution seeds the incumbent, typically a greedy answer, so every later
    // state is measured against it from the first pop.
    public static Variation SeededIncumbent { get; } = new()
    {
        Concept = typeof(BoundedOptimization),
        Title = "Seeded incumbent",
        Change = "a caller's complete solution seeds the incumbent, so pruning measures every state against it from the first pop",
    };
}
