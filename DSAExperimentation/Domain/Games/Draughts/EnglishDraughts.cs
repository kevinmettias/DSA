namespace DSAExperimentation.Domain.Games.Draughts;

// English draughts, American checkers: eight by eight, three rows of men, men capturing forward only,
// kings stepping one square, and any capture allowed when several are open.
/// <summary>English draughts (checkers): 8x8, men capture forward, kings step, any capture.</summary>
public readonly struct EnglishDraughts : IDraughtsRules
{
    private const int BoardSide = 8;
    private const int StartingRows = 3;

    /// <summary>Eight.</summary>
    public static int Side => BoardSide;

    /// <summary>Three.</summary>
    public static int RowsOfMen => StartingRows;

    /// <summary>No: men capture forward only.</summary>
    public static bool MenCaptureBackward => false;

    /// <summary>No: kings step one square.</summary>
    public static bool FlyingKings => false;

    /// <summary>No: any capture may be played.</summary>
    public static bool LongestCaptureRequired => false;
}
