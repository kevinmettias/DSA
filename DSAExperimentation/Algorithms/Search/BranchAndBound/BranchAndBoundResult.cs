namespace DSAExperimentation.Algorithms.Search.BranchAndBound;

// What a branch-and-bound search found: whether any complete state was reached, its objective, and
// the state itself. A search that pruned or exhausted everything reports false, and the objective is
// then meaningless rather than a minimum over nothing.
/// <summary>The best complete state a branch-and-bound search reached, or that it reached none.</summary>
/// <typeparam name="TState">The state type.</typeparam>
/// <typeparam name="TScore">The objective's type.</typeparam>
/// <param name="Found">Whether a complete state was reached at all.</param>
/// <param name="Objective">The best objective found; meaningless when <paramref name="Found"/> is false.</param>
/// <param name="Solution">The state with the best objective; default when <paramref name="Found"/> is false.</param>
public readonly record struct BranchAndBoundResult<TState, TScore>(
    bool Found,
    TScore Objective,
    TState Solution);
