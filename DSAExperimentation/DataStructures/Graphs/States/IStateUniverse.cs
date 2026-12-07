namespace DSAExperimentation.DataStructures.Graphs.States;

// The numbering of a state space, apart from its moves (round 7, G4): how many states there are and
// which state a number names. StateSpaceVertices reads only this to rank the states as a dense vertex
// universe; it never asks a state's moves.
/// <summary>A finite set of states, numbered.</summary>
/// <typeparam name="TState">One state of the space.</typeparam>
public interface IStateUniverse<TState>
{
    /// <summary>How many states the space holds.</summary>
    int StateCount { get; }

    /// <summary>Names one state by its number.</summary>
    /// <param name="index">The state's number, in [0, <see cref="StateCount"/>).</param>
    /// <returns>The state numbered <paramref name="index"/>.</returns>
    TState StateAt(int index);
}
