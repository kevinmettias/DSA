using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Threats;

/// <summary>Finds a move that wins on the spot, in a game decided only at its end: threats of order zero.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <typeparam name="TScore">The game's score, below zero for a player who has lost.</typeparam>
/// <param name="game">The game's rules.</param>
public readonly struct WinAtOnce<TGame, TState, TScore>(TGame game) : IForcedWin<TState>
    where TGame : struct, IAlternatingGame<TState, TScore>
    where TScore : INumber<TScore>
{
    /// <inheritdoc/>
    public bool TryFind(TState state, out int move)
    {
        var moveCount = game.MoveCount(state);

        for (move = 0; move < moveCount; move++)
        {
            var after = game.Next(state, move);

            if (game.MoveCount(after) == 0 && game.ValueWhenOver(after) < TScore.Zero)
            {
                return true;
            }
        }

        move = -1;
        return false;
    }
}
