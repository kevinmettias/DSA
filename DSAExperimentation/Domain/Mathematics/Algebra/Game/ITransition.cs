namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// The review's Domain discussion (the architecture review of 2026-12-04, its Domain passage) asks for
// shared state-transition capabilities at the weakest meaningful contract, beside the richer game
// contracts. This is that weakest contract: a position has a numbered set of moves, and each move
// names the position it leaves. It states no score, no outcome, no turn order and no finiteness - the
// impartial, alternating and graph forms each add what their own question needs, and an algorithm
// that only walks moves takes this and works over all three.
//
// Moves are numbered 0 to MoveCount - 1, the shape every game contract in this folder already uses, so
// no move list is allocated and a walk is a loop over the numbers.
/// <summary>A position with numbered moves, each naming the position it leaves.</summary>
/// <typeparam name="TState">A position, with whatever turn information its contract implies.</typeparam>
public interface ITransition<TState>
{
    /// <summary>Counts the moves from a position.</summary>
    /// <param name="state">The position.</param>
    /// <returns>How many moves there are; zero when no move is left.</returns>
    int MoveCount(TState state);

    /// <summary>Finds the position a move leaves.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>.</param>
    /// <returns>The position after the move.</returns>
    TState Next(TState state, int move);
}
