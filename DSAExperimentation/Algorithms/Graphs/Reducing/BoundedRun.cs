namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// A bounded run's outcome beside the state it ended with (C2): the full result when it completed, the
// partial one - defined by the algorithm that ran - when a stack ran out.
/// <summary>The outcome of a bounded run and the state it ended with.</summary>
/// <typeparam name="TState">The run's state.</typeparam>
/// <param name="Outcome">How the run ended.</param>
/// <param name="State">The state at the end: the full result when completed, the partial one otherwise.</param>
public readonly record struct BoundedRun<TState>(RunOutcome Outcome, TState State);
