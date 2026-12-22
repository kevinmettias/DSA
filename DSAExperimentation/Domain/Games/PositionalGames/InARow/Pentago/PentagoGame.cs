using System.Numerics;
using DSAExperimentation.Domain.Computing.Binary;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;

// Pentago as a two-player alternating game a generic solver plays, over BitboardPosition: the mover's
// marbles and the opponent's. A move is an empty cell and a turn of one block either way, numbered
// cell by cell, so there are eight moves per empty cell on the classic board; it places the mover's
// marble, turns the block unless that marble already won, and hands the position over. The game ends
// once either player holds a line or the board is full, and a finished position is worth +1 to the
// player to move if only they hold a line (the opponent's turn gave it to them), -1 if only the
// opponent does, and 0 if both or neither do.
/// <summary>Pentago as an alternating game over bit-mask positions.</summary>
/// <typeparam name="TShape">The board's shape, such as <see cref="ClassicPentago"/>.</typeparam>
public readonly struct PentagoGame<TShape> : IAlternatingGame<BitboardPosition, int>
    where TShape : struct, IPentagoShape
{
    private const int Win = 1;
    private const int Loss = -1;
    private const int Draw = 0;
    private const int Directions = 2;
    private const int MaskCells = 64;

    private static int MovesPerCell => PentagoRules<TShape>.BlockCount * Directions;

    private static ulong FullBoard => MnkGame<TShape>.CellCount == MaskCells ? ulong.MaxValue : (1UL << MnkGame<TShape>.CellCount) - 1;

    /// <summary>Counts the moves: eight per empty cell on the classic board, or none once the game is over.</summary>
    /// <param name="state">The position.</param>
    /// <returns>How many moves the player to move has.</returns>
    public int MoveCount(BitboardPosition state) =>
        IsOver(state) ? 0 : (MnkGame<TShape>.CellCount - BitOperations.PopCount(state.Claimed)) * MovesPerCell;

    /// <summary>Plays a move: a marble on an empty cell, then a block's quarter turn unless the marble won.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move's number: the empty cell's ordinal times the turns per cell, plus the block times two, plus one for anticlockwise.</param>
    /// <returns>The position after the move, from the opponent's side.</returns>
    public BitboardPosition Next(BitboardPosition state, int move)
    {
        // A move past the last empty cell selects no bit and places no marble.
        var cell = RankSelect.Select(~state.Claimed & FullBoard, move / MovesPerCell);
        var mover = state.Mover | (cell < MaskCells ? 1UL << cell : 0);
        var opponent = state.Opponent;

        if (!PentagoRules<TShape>.HasLine(mover))
        {
            var block = move % MovesPerCell / Directions;
            var clockwise = move % Directions == 0;
            mover = PentagoRules<TShape>.Turn(mover, block, clockwise);
            opponent = PentagoRules<TShape>.Turn(opponent, block, clockwise);
        }

        return new BitboardPosition(opponent, mover, IsLost: false);
    }

    /// <summary>Nothing: Pentago is won, lost or drawn only at its end.</summary>
    /// <param name="state">The position before the move.</param>
    /// <param name="move">The move.</param>
    /// <returns>Zero.</returns>
    public int Gain(BitboardPosition state, int move) => 0;

    /// <summary>Values a finished position for the player to move: a win, a loss or a draw.</summary>
    /// <param name="state">The finished position.</param>
    /// <returns>+1 if only the mover holds a line, -1 if only the opponent does, otherwise 0.</returns>
    public int ValueWhenOver(BitboardPosition state) =>
        (PentagoRules<TShape>.HasLine(state.Mover), PentagoRules<TShape>.HasLine(state.Opponent)) switch
        {
            (true, false) => Win,
            (false, true) => Loss,
            _ => Draw,
        };

    private static bool IsOver(BitboardPosition state) =>
        state.Claimed == FullBoard
        || PentagoRules<TShape>.HasLine(state.Mover)
        || PentagoRules<TShape>.HasLine(state.Opponent);
}
