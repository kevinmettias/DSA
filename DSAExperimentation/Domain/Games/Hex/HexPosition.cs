using System.Numerics;

namespace DSAExperimentation.Domain.Games.Hex;

// A Hex position on a board of at most 64 cells, as a value: each player's stones as a bit mask, bit c
// for cell c. The players alternate and the vertical player moves first, so the player to move is
// the vertical one exactly when both have as many stones. It is the functional form of a board, a new
// value for every move and nothing to undo.
/// <summary>A Hex position: each player's stones as a bit mask.</summary>
/// <param name="Vertical">The cells the vertical player holds.</param>
/// <param name="Horizontal">The cells the horizontal player holds.</param>
public readonly record struct HexPosition(ulong Vertical, ulong Horizontal)
{
    /// <summary>The player whose turn it is: vertical when both hold as many stones.</summary>
    public HexPlayer ToMove =>
        BitOperations.PopCount(Vertical) == BitOperations.PopCount(Horizontal) ? HexPlayer.Vertical : HexPlayer.Horizontal;

    /// <summary>The cells either player holds.</summary>
    public ulong Occupied => Vertical | Horizontal;

    /// <summary>Reads each cell's stone.</summary>
    /// <param name="cells">Where each cell's stone is written, one entry per cell of the board.</param>
    public void Fill(Span<HexPlayer> cells)
    {
        for (var cell = 0; cell < cells.Length; cell++)
        {
            var bit = 1UL << cell;
            cells[cell] = (Vertical & bit) != 0 ? HexPlayer.Vertical
                : (Horizontal & bit) != 0 ? HexPlayer.Horizontal
                : HexPlayer.None;
        }
    }
}
