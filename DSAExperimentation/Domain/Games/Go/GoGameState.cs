using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Games.Go;

// Where a game of Go stands: the board, whose turn it is, the board before the last move (what the
// simple ko rule bars restoring), every board the game has passed through (what positional superko
// bars), and how many passes in a row have just been made; two end the game.
/// <summary>A game of Go in progress: the board, the player to move, and what the ko rules remember.</summary>
/// <param name="Board">The board now.</param>
/// <param name="ToMove">The player to move.</param>
/// <param name="Previous">The board before the last move, or null at the start.</param>
/// <param name="History">Every board of the game so far, this one included.</param>
/// <param name="Passes">How many passes in a row ended the move sequence so far.</param>
public sealed record GoGameState(GoBoard Board, GoStone ToMove, GoBoard? Previous, ImmutableHashSet<GoBoard> History, int Passes)
{
    private const int PassesToEnd = 2;

    /// <summary>Whether the game is over: two passes in a row.</summary>
    public bool IsOver => Passes >= PassesToEnd;
}
