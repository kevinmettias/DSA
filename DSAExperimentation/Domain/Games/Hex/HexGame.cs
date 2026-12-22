using System.Numerics;
using DSAExperimentation.Domain.Computing.Binary;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Games.Hex;

// Hex as a two-player alternating game a generic solver plays: a move puts the mover's stone on an
// empty cell, numbered by the empty cells in order, and the game ends once the player who just moved
// has joined their sides, leaving the player to move lost. A win or loss is all there is, so a move
// gains nothing and a finished position is worth -1 to the player to move; the Hex theorem means a
// full board has always ended the game, so no position is a draw. Nash's strategy-stealing argument
// shows the first player wins on every board; the tests watch negamax find it on the smallest ones.
/// <summary>Hex on a board of at most 64 cells, as an alternating game over bit-mask positions.</summary>
/// <param name="board">The rhombus played on, of side at most 8.</param>
public readonly struct HexGame(HexBoard board) : IAlternatingGame<HexPosition, int>
{
    private const int Loss = -1;
    private const int MaskCells = 64;

    /// <summary>Counts the moves: every empty cell, or none once the player who just moved has won.</summary>
    /// <param name="state">The position.</param>
    /// <returns>How many moves the player to move has.</returns>
    public int MoveCount(HexPosition state)
    {
        var cells = board.CellCount <= MaskCells ? stackalloc HexPlayer[board.CellCount] : new HexPlayer[board.CellCount];
        state.Fill(cells);
        var justMoved = state.ToMove == HexPlayer.Vertical ? HexPlayer.Horizontal : HexPlayer.Vertical;

        return board.Joins(cells, justMoved) ? 0 : board.CellCount - BitOperations.PopCount(state.Occupied);
    }

    /// <summary>Plays a move: the mover's stone on the move-th empty cell.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>: which empty cell, in cell order.</param>
    /// <returns>The position after the move.</returns>
    public HexPosition Next(HexPosition state, int move)
    {
        var empty = ~state.Occupied & (board.CellCount == MaskCells ? ulong.MaxValue : (1UL << board.CellCount) - 1);

        // A move past the last empty cell selects no bit and places no stone.
        var cell = RankSelect.Select(empty, move);
        var stone = cell < MaskCells ? 1UL << cell : 0;

        return state.ToMove == HexPlayer.Vertical
            ? state with { Vertical = state.Vertical | stone }
            : state with { Horizontal = state.Horizontal | stone };
    }

    /// <summary>Nothing: Hex is won or lost only at its end.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain(HexPosition state, int move) => 0;

    /// <summary>A loss: the game ends only when the opponent has joined their sides.</summary>
    /// <param name="state">The finished position.</param>
    /// <returns>-1.</returns>
    public int ValueWhenOver(HexPosition state) => Loss;
}
