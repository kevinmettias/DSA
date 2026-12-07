namespace DSAExperimentation.Domain.Games.Go;

// Playing Go under a rule set. A move puts the mover's stone on an empty point; every opposing group
// it leaves without a liberty is captured; then, if its own group has no liberty left, the move is
// suicide, illegal unless the rules allow it, in which case that group is removed. A capture comes
// first, so a stone played into a point with no liberty is legal when it captures. Finally the
// position must not repeat what the ko rule bars: the board before the opponent's move under the
// simple rule, any board of the game under positional superko. Passing is always legal, and two
// passes in a row end the game, which is then scored by area (GoBoard.AreaScore).
/// <summary>Go's moves under a rule set: play, capture, suicide and ko, and passing.</summary>
/// <typeparam name="TRules">The rule set, such as <see cref="TrompTaylorRules"/>.</typeparam>
public static class GoGame<TRules>
    where TRules : struct, IGoRules
{
    /// <summary>The start of a game on an empty board, Black to move.</summary>
    /// <param name="side">The board's side.</param>
    /// <returns>The opening state.</returns>
    public static GoGameState Start(int side)
    {
        var board = new GoBoard(side);
        return new GoGameState(board, GoStone.Black, null, [board], 0);
    }

    /// <summary>Plays a stone, when the move is legal.</summary>
    /// <param name="state">The game before the move.</param>
    /// <param name="point">The point played, numbered row by row.</param>
    /// <param name="next">The game after the move; the same game when the move is illegal.</param>
    /// <returns>Whether the move is legal: an empty point, not barred suicide, and no barred repetition.</returns>
    public static bool TryPlay(GoGameState state, int point, out GoGameState next)
    {
        next = state;

        if (state.IsOver || state.Board.StoneAt(point) != GoStone.Empty)
        {
            return false;
        }

        var opponent = Opponent(state.ToMove);
        var board = state.Board.With(point, state.ToMove).WithoutDeadGroups(opponent);

        if (board.LibertiesOf(point) == 0)
        {
            if (!TRules.AllowsSuicide)
            {
                return false;
            }

            board = board.WithoutDeadGroups(state.ToMove);
        }

        var repeats = TRules.UsesPositionalSuperko ? state.History.Contains(board) : board.Equals(state.Previous);

        if (repeats)
        {
            return false;
        }

        next = new GoGameState(board, opponent, state.Board, state.History.Add(board), 0);
        return true;
    }

    /// <summary>Passes: the board stays, and the opponent moves.</summary>
    /// <param name="state">The game before the pass.</param>
    /// <returns>The game after it, over when it is the second pass in a row.</returns>
    public static GoGameState Pass(GoGameState state) =>
        state with { ToMove = Opponent(state.ToMove), Previous = state.Board, Passes = state.Passes + 1 };

    private static GoStone Opponent(GoStone color) => color == GoStone.Black ? GoStone.White : GoStone.Black;
}
