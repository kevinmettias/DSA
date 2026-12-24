using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// A game in which both players keep to a position's candidate moves: forward pruning as a game of its
// own rather than a sixth axis of the search, so negamax, alpha-beta, a transposition table and the
// Monte Carlo search all prune the same way and none was changed for it. Its value is what best play
// among the candidates is worth, which is the whole game's only when no best move was dropped.
/// <summary>A game cut down to the candidate moves of each position.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TCandidates">Which moves to keep.</typeparam>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <typeparam name="TScore">The game's score.</typeparam>
/// <param name="game">The game's rules.</param>
/// <param name="candidates">Which moves to keep.</param>
public readonly struct CandidateGame<TGame, TCandidates, TState, TScore>(TGame game, TCandidates candidates)
    : IAlternatingGame<TState, TScore>
    where TGame : struct, IAlternatingGame<TState, TScore>
    where TCandidates : struct, ICandidateMoves<TState>
    where TScore : INumber<TScore>
{
    /// <summary>Finds the whole game's number for a move of this one.</summary>
    /// <param name="state">The position.</param>
    /// <param name="move">The move's number here.</param>
    /// <returns>Its number in the whole game.</returns>
    public int MoveInGame(TState state, int move) => candidates.MoveOf(state, move);

    /// <inheritdoc/>
    public int MoveCount(TState state) => game.MoveCount(state) == 0 ? 0 : candidates.Count(state);

    /// <inheritdoc/>
    public TState Next(TState state, int move) => game.Next(state, candidates.MoveOf(state, move));

    /// <inheritdoc/>
    public TScore Gain(TState state, int move) => game.Gain(state, candidates.MoveOf(state, move));

    /// <inheritdoc/>
    public TScore ValueWhenOver(TState state) => game.ValueWhenOver(state);
}
