namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;

// Pentago (Tomas Flodén, 2005): a six by six board of four three by three blocks, five in a row to
// win.
/// <summary>Pentago: six by six in four blocks of three, five in a row to win.</summary>
public readonly struct ClassicPentago : IPentagoShape
{
    private const int Side = 6;
    private const int RunToWin = 5;
    private const int Block = 3;

    /// <summary>Six.</summary>
    public static int Columns => Side;

    /// <summary>Six.</summary>
    public static int Rows => Side;

    /// <summary>Five.</summary>
    public static int InARow => RunToWin;

    /// <summary>Three: the board is four blocks.</summary>
    public static int BlockSide => Block;
}
