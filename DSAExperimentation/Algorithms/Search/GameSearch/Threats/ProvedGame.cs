using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Threats;

// Lets any search stop where a proof takes over. A position whose player to move has a proved win is
// treated as finished and worth the win, so negamax, alpha-beta and the Monte Carlo search all end their
// lines there, sooner than the rules would. In a game that is won or lost and no more, values are
// unchanged, since a proof is never wrong; a proof that misses a win only leaves more to search.
//
// The start position must not itself be proved: there would be no move to choose, and the proof already
// names one.
/// <summary>A game that is over as soon as its player to move has a proved win.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TWin">The method that proves wins.</typeparam>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <typeparam name="TScore">The game's score.</typeparam>
/// <param name="game">The game's rules.</param>
/// <param name="win">The method that proves wins.</param>
/// <param name="winValue">What a win is worth to the player who has it.</param>
public readonly struct ProvedGame<TGame, TWin, TState, TScore>(TGame game, TWin win, TScore winValue)
    : IAlternatingGame<TState, TScore>
    where TGame : struct, IAlternatingGame<TState, TScore>
    where TWin : struct, IForcedWin<TState>
    where TScore : INumber<TScore>
{
    /// <inheritdoc/>
    public int MoveCount(TState state)
    {
        var moveCount = game.MoveCount(state);

        return moveCount > 0 && win.TryFind(state, out _) ? 0 : moveCount;
    }

    /// <inheritdoc/>
    public TState Next(TState state, int move) => game.Next(state, move);

    /// <inheritdoc/>
    public TScore Gain(TState state, int move) => game.Gain(state, move);

    /// <inheritdoc/>
    public TScore ValueWhenOver(TState state) => game.MoveCount(state) == 0 ? game.ValueWhenOver(state) : winValue;
}
