namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

// A Quarto position as a value: every cell's piece packed into Board, a cell's attributes at its
// cell number times the attribute count; which cells are occupied; the piece the player to move must
// place, chosen for them by the opponent, or -1 before any piece is chosen and once none is left to
// choose; and which pieces have been chosen so far.
/// <summary>A Quarto position: the pieces on the board, the piece in hand, and the pieces used.</summary>
/// <param name="Board">Each occupied cell's piece, Attributes bits a cell.</param>
/// <param name="Occupied">The occupied cells, bit c for cell c.</param>
/// <param name="InHand">The piece the player to move must place, or -1 when there is none.</param>
/// <param name="Used">The pieces chosen so far, placed or in hand, bit p for piece p.</param>
public readonly record struct QuartoPosition(ulong Board, ulong Occupied, int InHand, ulong Used)
{
    /// <summary>The opening: an empty board and no piece chosen.</summary>
    public static QuartoPosition Start { get; } = new(0, 0, -1, 0);
}
