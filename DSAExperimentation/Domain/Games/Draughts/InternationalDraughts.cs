namespace DSAExperimentation.Domain.Games.Draughts;

// International draughts: ten by ten, four rows of men, men capturing backward too, flying kings, and
// the capture taking the most pieces compulsory.
/// <summary>International draughts: 10x10, men capture both ways, flying kings, the longest capture.</summary>
public readonly struct InternationalDraughts : IDraughtsRules
{
    private const int BoardSide = 10;
    private const int StartingRows = 4;

    /// <summary>Ten.</summary>
    public static int Side => BoardSide;

    /// <summary>Four.</summary>
    public static int RowsOfMen => StartingRows;

    /// <summary>Yes: men capture backward as well.</summary>
    public static bool MenCaptureBackward => true;

    /// <summary>Yes: kings fly.</summary>
    public static bool FlyingKings => true;

    /// <summary>Yes: the capture taking the most pieces must be played.</summary>
    public static bool LongestCaptureRequired => true;
}
