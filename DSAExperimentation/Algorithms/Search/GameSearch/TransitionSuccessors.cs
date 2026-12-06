using DSAExperimentation.Domain.Mathematics.GameTheory;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Any transition system as a graph: a position's successors are the positions its numbered moves lead
// to, so every algorithm over ISuccessors - breadth-first distances, reachability, components,
// eccentricity - runs over game positions with no game-specific copy. The review's topology question was
// whether such relationships give real computational reuse rather than a view nobody uses; this is the
// reuse: the fewest moves to every reachable position is BreadthFirstDistances over this adapter.
//
// It asks only ITransition, the weakest game contract, so it serves the impartial, alternating and
// graph forms alike, and it needs no universe: positions are discovered from a start, which suits a
// game whose positions are never enumerated (IStateSpace, the finite enumerable state space, has its own
// adapter, StateSpaceSuccessors). No move list is built: the children view reads moves by number.
/// <summary>A transition system's positions as graph vertices, each move an edge to the position it leads to.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TTransition">The transition system.</typeparam>
/// <param name="transitions">The transition system whose moves are the edges.</param>
public readonly struct TransitionSuccessors<TState, TTransition>(TTransition transitions)
    : ISuccessors<TState, TransitionChildren<TState, TTransition>>
    where TState : notnull
    where TTransition : struct, ITransition<TState>
{
    private readonly TTransition _transitions = transitions;

    /// <summary>The positions a position's moves lead to.</summary>
    /// <param name="vertex">The position.</param>
    /// <returns>A view of its successors, one per move.</returns>
    public TransitionChildren<TState, TTransition> Successors(TState vertex) => new(_transitions, vertex);
}

/// <summary>The positions one position's moves lead to, read move by move.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TTransition">The transition system.</typeparam>
/// <param name="transitions">The transition system.</param>
/// <param name="state">The position whose moves are read.</param>
public readonly struct TransitionChildren<TState, TTransition>(TTransition transitions, TState state) : IChildren<TState>
    where TTransition : struct, ITransition<TState>
{
    private readonly TTransition _transitions = transitions;
    private readonly TState _state = state;

    /// <summary>How many moves the position has.</summary>
    public int Count => _transitions.MoveCount(_state);

    /// <summary>The position a move leads to.</summary>
    /// <param name="index">The move's number, from 0 below <see cref="Count"/>.</param>
    /// <returns>The resulting position.</returns>
    public TState Get(int index) => _transitions.Next(_state, index);
}
