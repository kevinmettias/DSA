using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Games.Go;

// Go as a two-player alternating game a generic solver plays. A move is a legal point, numbered by the
// legal points in order, and the pass is the last move, so there is always one until two passes end the
// game. The score is the area each player holds at the end, the mover's less the opponent's, with no
// komi: a constant added to one side moves every value by as much and changes no choice.
//
// A state remembers every board of its game, which the superko rule needs, so two games that reach one
// board by different moves are different states; a search that expects positions to recur finds none.
/// <summary>Go as an alternating game, scored by area.</summary>
/// <typeparam name="TRules">The rule set, such as <see cref="TrompTaylorRules"/>.</typeparam>
public readonly struct GoPlay<TRules> : IAlternatingGame<GoGameState, int>, IPassing<GoGameState>
    where TRules : struct, IGoRules
{
    /// <summary>The number <see cref="PointOf"/> gives the pass.</summary>
    public const int PassPoint = -1;

    /// <summary>Finds the point a move plays.</summary>
    /// <param name="state">The game before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>.</param>
    /// <returns>The point, or <see cref="PassPoint"/> for the pass.</returns>
    public static int PointOf(GoGameState state, int move)
    {
        for (var point = 0; point < state.Board.PointCount; point++)
        {
            if (GoGame<TRules>.TryPlay(state, point, out _) && move-- == 0)
            {
                return point;
            }
        }

        return PassPoint;
    }

    /// <summary>Counts the moves: every legal point and the pass, or none once two passes have ended the game.</summary>
    /// <param name="state">The game.</param>
    /// <returns>How many moves the player to move has.</returns>
    public int MoveCount(GoGameState state)
    {
        if (state.IsOver)
        {
            return 0;
        }

        var count = 1;

        for (var point = 0; point < state.Board.PointCount; point++)
        {
            count += GoGame<TRules>.TryPlay(state, point, out _) ? 1 : 0;
        }

        return count;
    }

    /// <summary>Plays a move: a stone on the move-th legal point, or the pass.</summary>
    /// <param name="state">The game before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>.</param>
    /// <returns>The game after the move.</returns>
    public GoGameState Next(GoGameState state, int move)
    {
        var point = PointOf(state, move);

        return point != PassPoint && GoGame<TRules>.TryPlay(state, point, out var next) ? next : GoGame<TRules>.Pass(state);
    }

    /// <summary>Hands the turn over without counting a pass toward the game's end.</summary>
    /// <param name="state">The game.</param>
    /// <returns>The same game with the other player to move.</returns>
    public GoGameState Pass(GoGameState state) => GoGame<TRules>.Pass(state) with { Passes = state.Passes };

    /// <summary>Nothing: Go is scored only at its end.</summary>
    /// <param name="state">The game before the move.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain(GoGameState state, int move) => 0;

    /// <summary>Scores a finished game for the player to move: their area less the opponent's.</summary>
    /// <param name="state">The finished game.</param>
    /// <returns>The difference in points.</returns>
    public int ValueWhenOver(GoGameState state)
    {
        var (black, white) = state.Board.AreaScore();

        return state.ToMove == GoStone.Black ? black - white : white - black;
    }
}
