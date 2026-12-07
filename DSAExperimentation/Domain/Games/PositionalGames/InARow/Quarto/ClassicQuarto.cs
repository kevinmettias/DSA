namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

// Quarto (Blaise Müller, 1991): sixteen pieces, tall or short, dark or light, round or square, hollow
// or solid, on a four by four board, four in a row sharing an attribute to win.
/// <summary>Quarto: four by four, four in a row, pieces of four binary attributes.</summary>
public readonly struct ClassicQuarto : IQuartoShape
{
    private const int Side = 4;
    private const int PieceAttributes = 4;

    /// <summary>Four.</summary>
    public static int Columns => Side;

    /// <summary>Four.</summary>
    public static int Rows => Side;

    /// <summary>Four.</summary>
    public static int InARow => Side;

    /// <summary>Four: height, color, shape and fill.</summary>
    public static int Attributes => PieceAttributes;
}
