namespace DSAExperimentation.Domain.Games.Minesweeper;

// A Minesweeper difficulty: the board's size and how many mines it hides. The three Windows
// Minesweeper shipped with are the levels in common use, each a named value.
/// <summary>A Minesweeper difficulty: rows, columns and mines.</summary>
/// <param name="Rows">The board's rows.</param>
/// <param name="Columns">The board's columns.</param>
/// <param name="Mines">How many mines the board hides.</param>
public readonly record struct MinesweeperLevel(int Rows, int Columns, int Mines)
{
    private const int BeginnerSide = 9;
    private const int BeginnerMines = 10;
    private const int IntermediateSide = 16;
    private const int IntermediateMines = 40;
    private const int ExpertRows = 16;
    private const int ExpertColumns = 30;
    private const int ExpertMines = 99;

    /// <summary>Beginner: 9 by 9 with 10 mines.</summary>
    public static MinesweeperLevel Beginner { get; } = new(BeginnerSide, BeginnerSide, BeginnerMines);

    /// <summary>Intermediate: 16 by 16 with 40 mines.</summary>
    public static MinesweeperLevel Intermediate { get; } = new(IntermediateSide, IntermediateSide, IntermediateMines);

    /// <summary>Expert: 16 rows by 30 columns with 99 mines.</summary>
    public static MinesweeperLevel Expert { get; } = new(ExpertRows, ExpertColumns, ExpertMines);

    /// <summary>The share of cells that hide a mine.</summary>
    public double Density => (double)Mines / (Rows * Columns);
}
