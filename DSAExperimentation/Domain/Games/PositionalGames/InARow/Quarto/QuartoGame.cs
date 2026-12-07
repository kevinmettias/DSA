using System.Numerics;
using DSAExperimentation.Domain.Mathematics.GameTheory;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

// Quarto as a two-player alternating game a generic solver plays. The first player opens by choosing a
// piece for the second; after that a move places the piece in hand on an empty cell and chooses a
// piece for the opponent from those left, numbered cell by cell and, within a cell, by the pieces
// left in order. Placing a piece that completes a winning line wins at once, so the game ends there,
// the player to move having lost; it also ends, drawn, when no cell or no piece is left to play. A
// move gains nothing, so a finished position is worth -1 to the player to move when the board holds a
// winning line and 0 otherwise.
/// <summary>Quarto as an alternating game: choose the opponent's piece, then place and choose in turn.</summary>
/// <typeparam name="TShape">The board's shape and the pieces' attributes, such as <see cref="ClassicQuarto"/>.</typeparam>
public readonly struct QuartoGame<TShape> : IAlternatingGame<QuartoPosition, int>
    where TShape : struct, IQuartoShape
{
    private const int Loss = -1;
    private const int Draw = 0;
    private const int NoPiece = -1;

    /// <summary>Counts the moves: a choice of piece at the opening, then each empty cell times each piece left, and none at the end.</summary>
    /// <param name="state">The position.</param>
    /// <returns>How many moves the player to move has.</returns>
    public int MoveCount(QuartoPosition state)
    {
        if (QuartoRules<TShape>.HasWinningLine(state.Board, state.Occupied))
        {
            return 0;
        }

        var left = PiecesLeft(state.Used);

        // No piece is in hand only at the opening, a choice of any piece, and once no piece is left.
        if (state.InHand == NoPiece)
        {
            return left;
        }

        return EmptyCells(state.Occupied) * Math.Max(1, left);
    }

    /// <summary>Plays a move: the opening choice, or a placement and a choice for the opponent.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move's number, from 0 below <see cref="MoveCount"/>.</param>
    /// <returns>The position after the move, the opponent to move.</returns>
    public QuartoPosition Next(QuartoPosition state, int move)
    {
        if (state.InHand == NoPiece)
        {
            var opening = NthPieceLeft(state.Used, move);
            return state with { InHand = opening, Used = state.Used | (1UL << opening) };
        }

        var left = PiecesLeft(state.Used);
        var choices = Math.Max(1, left);
        var cell = NthEmptyCell(state.Occupied, move / choices);
        var board = QuartoRules<TShape>.Place(state.Board, cell, state.InHand);
        var occupied = state.Occupied | (1UL << cell);

        if (left == 0 || QuartoRules<TShape>.HasWinningLine(board, occupied))
        {
            return new QuartoPosition(board, occupied, NoPiece, state.Used);
        }

        var next = NthPieceLeft(state.Used, move % choices);
        return new QuartoPosition(board, occupied, next, state.Used | (1UL << next));
    }

    /// <summary>Nothing: Quarto is won, lost or drawn only at its end.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain(QuartoPosition state, int move) => 0;

    /// <summary>Values a finished position for the player to move: a loss when the board holds a winning line, else a draw.</summary>
    /// <param name="state">The finished position.</param>
    /// <returns>-1 or 0.</returns>
    public int ValueWhenOver(QuartoPosition state) =>
        QuartoRules<TShape>.HasWinningLine(state.Board, state.Occupied) ? Loss : Draw;

    private static int PiecesLeft(ulong used) => QuartoRules<TShape>.PieceCount - BitOperations.PopCount(used);

    private static int EmptyCells(ulong occupied) => MnkGame<TShape>.CellCount - BitOperations.PopCount(occupied);

    private static int NthPieceLeft(ulong used, int ordinal) => NthClearBit(used, ordinal);

    private static int NthEmptyCell(ulong occupied, int ordinal) => NthClearBit(occupied, ordinal);

    // The ordinal-th clear bit, counting from bit 0.
    private static int NthClearBit(ulong mask, int ordinal)
    {
        var clear = ~mask;

        for (var skipped = 0; skipped < ordinal; skipped++)
        {
            clear &= clear - 1;
        }

        return BitOperations.TrailingZeroCount(clear);
    }
}
