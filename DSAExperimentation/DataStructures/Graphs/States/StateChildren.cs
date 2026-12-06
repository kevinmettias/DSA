using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.States;

// The children view StateSpaceSuccessors returns: the kept states one move away, written into the one
// buffer the space sizes and read in the order the space wrote them. A state's successors can arrive
// as more than the space's MaxSuccessors only if the space breaks its own contract, so the buffer is
// sized once and never grows.
/// <summary>A state's kept successors, read from the one buffer the state space's moves are written into.</summary>
/// <typeparam name="TState">One state of the space.</typeparam>
/// <param name="states">The buffer the moves were written into.</param>
/// <param name="count">How many of its leading states belong to this view.</param>
public readonly struct StateChildren<TState>(TState[] states, int count) : IChildren<TState>
{
    /// <inheritdoc/>
    public int Count => count;

    /// <inheritdoc/>
    public TState Get(int index)
    {
        if ((uint)index >= (uint)count)
        {
            throw new IndexOutOfRangeException();
        }

        return states[index];
    }
}
