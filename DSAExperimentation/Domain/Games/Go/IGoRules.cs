namespace DSAExperimentation.Domain.Games.Go;

// Where Go's rule sets differ on which moves are legal: whether a move may leave its own group without
// liberties, removing it (suicide), and how repetition is barred, by the simple ko rule (no immediate
// recapture that restores the position before the opponent's move) or by positional superko (no
// position of the game may recur). Scoring by area, stones plus the empty points only one color
// reaches, is exact and shared; territory scoring needs the players to agree which stones are dead,
// which no rule decides alone, so it is not offered.
/// <summary>A Go rule set's choices about move legality: suicide and the ko rule.</summary>
public interface IGoRules
{
    /// <summary>Whether a move may leave its own group without liberties, which then leaves the board.</summary>
    static abstract bool AllowsSuicide { get; }

    /// <summary>Whether every earlier position of the game is barred, rather than only the one before the opponent's move.</summary>
    static abstract bool UsesPositionalSuperko { get; }
}
