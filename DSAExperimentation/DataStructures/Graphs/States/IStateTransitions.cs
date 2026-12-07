namespace DSAExperimentation.DataStructures.Graphs.States;

// The moves of a state space, apart from any numbering of its states (round 7, G4): the states one move
// away from a state, written into a buffer the reader owns, and the bound that sizes it. The bound
// cannot come apart from the writing - it is what makes a caller's buffer big enough - so this is the
// smallest piece of IStateSpace a search needs. A search over the states one move away reads only
// this, through StateSpaceSuccessors, so a space too large or unbounded to number - a sliding puzzle of
// 13 cells or more, whose count overflows - can be searched without stating a universe it does not have.
// A transition with no bound at all is ISuccessors itself.
/// <summary>The moves of a state space: the states one move away from a state, and the most any state has.</summary>
/// <typeparam name="TState">One state of the space.</typeparam>
public interface IStateTransitions<TState>
{
    /// <summary>The most successors any one state has, which sizes the buffer moves are written into.</summary>
    int MaxSuccessors { get; }

    /// <summary>Writes the states one move away from a state.</summary>
    /// <param name="state">The state moved from.</param>
    /// <param name="successors">Where to write them, at least <see cref="MaxSuccessors"/> long.</param>
    /// <returns>How many successors were written, from the start of <paramref name="successors"/>.</returns>
    int WriteSuccessors(TState state, Span<TState> successors);
}
