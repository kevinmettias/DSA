namespace DSAExperimentation.Domain.Games.Draughts;

// A draughts position as a value: each player's men and kings as bit masks over the board's dark
// squares, numbered row by row from the first player's side, and whose turn it is. The first player
// starts on the low rows and moves toward the high ones.
/// <summary>A draughts position: each player's men and kings over the dark squares, and the player to move.</summary>
/// <param name="FirstMen">The first player's men.</param>
/// <param name="FirstKings">The first player's kings.</param>
/// <param name="SecondMen">The second player's men.</param>
/// <param name="SecondKings">The second player's kings.</param>
/// <param name="FirstToMove">Whether the first player is to move.</param>
public readonly record struct DraughtsPosition(ulong FirstMen, ulong FirstKings, ulong SecondMen, ulong SecondKings, bool FirstToMove)
{
    /// <summary>Every occupied dark square.</summary>
    public ulong Occupied => FirstMen | FirstKings | SecondMen | SecondKings;
}
