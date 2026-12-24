using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Threats;

// Wins by threats alone (Thomsen's lambda search, 2000). Take any method that finds some forced wins. A
// move is a threat when, were the opponent to pass, that method would find one; the opponent must then
// answer, and most answers leave the win standing. So the attacker's moves are cut to the threats, and
// of the defender's answers only those after which the method finds nothing need a longer look. A win
// found this way is a real one, since every answer was tried; a win that needs a quiet move is missed.
//
// The result finds forced wins itself, so the orders nest. Over WinAtOnce it is a win by moves that each
// threaten to win at once, Gomoku's victory by continuous fours; over that it is a win by threes and
// fours, its victory by continuous threats (Allis, 1994); and so on up. ContinuousFours is the
// specialized form of the first, and WinByFours puts it under the second.
//
// The game is one decided at its end: its moves gain nothing.
/// <summary>Finds wins in which every move threatens a win some other method would find.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TPassing">How the turn is handed over.</typeparam>
/// <typeparam name="TWin">The method whose wins are threatened.</typeparam>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <typeparam name="TScore">The game's score, below zero for a player who has lost.</typeparam>
/// <param name="game">The game's rules.</param>
/// <param name="passing">How the turn is handed over.</param>
/// <param name="threatened">The method whose wins are threatened.</param>
/// <param name="mostThreats">The most threats to make before the threatened win is taken, 0 or more.</param>
public readonly struct ContinuousThreats<TGame, TPassing, TWin, TState, TScore>(
    TGame game, TPassing passing, TWin threatened, int mostThreats) : IForcedWin<TState>
    where TGame : struct, IAlternatingGame<TState, TScore>
    where TPassing : struct, IPassing<TState>
    where TWin : struct, IForcedWin<TState>
    where TScore : INumber<TScore>
{
    /// <inheritdoc/>
    public bool TryFind(TState state, out int move)
    {
        // Each pass allows one threat more than the last, so a short win is found before a long one.
        for (var threats = 0; threats <= mostThreats; threats++)
        {
            if (TryFindWithin(state, threats, out move))
            {
                return true;
            }
        }

        move = -1;
        return false;
    }

    private bool TryFindWithin(TState state, int threats, out int move)
    {
        if (threatened.TryFind(state, out move))
        {
            return true;
        }

        var moveCount = threats == 0 ? 0 : game.MoveCount(state);

        for (move = 0; move < moveCount; move++)
        {
            var after = game.Next(state, move);

            if (IsThreat(after) && EveryAnswerLoses(after, threats - 1))
            {
                return true;
            }
        }

        move = -1;
        return false;
    }

    // Whether the player who just moved would have the threatened win if the opponent passed.
    private bool IsThreat(TState after) =>
        game.MoveCount(after) > 0 && threatened.TryFind(passing.Pass(after), out _);

    private bool EveryAnswerLoses(TState state, int threats)
    {
        var answers = game.MoveCount(state);

        for (var answer = 0; answer < answers; answer++)
        {
            var after = game.Next(state, answer);
            var isLost = game.MoveCount(after) == 0
                ? game.ValueWhenOver(after) > TScore.Zero
                : TryFindWithin(after, threats, out _);

            if (!isLost)
            {
                return false;
            }
        }

        return true;
    }
}
