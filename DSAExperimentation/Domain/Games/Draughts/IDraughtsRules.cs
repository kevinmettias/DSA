namespace DSAExperimentation.Domain.Games.Draughts;

// Where the draughts family's rule sets differ, played on the dark squares of an even board: the
// board's side and how many rows of men each player starts with; whether men capture backward as well
// as forward; whether kings fly, moving and capturing any distance along a diagonal, or step one square;
// and whether the capture taking the most pieces must be played, rather than any capture. Everywhere a
// man steps one square diagonally forward, captures are compulsory and continue while they can, a
// captured piece leaves only when the move ends and may not be jumped twice, and a man crowns when its
// move ends on the far row. Rule sets that crown a man in the middle of a capture and let it go on as a
// king (Russian draughts) are outside this.
/// <summary>A draughts rule set: the board, the men's captures, the kings' reach, and the capture rule.</summary>
public interface IDraughtsRules
{
    /// <summary>The board's side, even, at most 10 so its dark squares fit a 64-bit mask.</summary>
    static abstract int Side { get; }

    /// <summary>How many rows of men each player starts with.</summary>
    static abstract int RowsOfMen { get; }

    /// <summary>Whether men capture backward as well as forward.</summary>
    static abstract bool MenCaptureBackward { get; }

    /// <summary>Whether kings move and capture any distance along a diagonal.</summary>
    static abstract bool FlyingKings { get; }

    /// <summary>Whether the capture taking the most pieces must be played.</summary>
    static abstract bool LongestCaptureRequired { get; }
}
