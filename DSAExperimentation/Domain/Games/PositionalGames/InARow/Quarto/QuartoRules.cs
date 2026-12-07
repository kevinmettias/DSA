namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

// Quarto's rules: a cell's piece, placing one, and whether the board holds a winning line, the m,n,k
// game's lines (MnkGame) each asked whether it is full and its pieces agree on an attribute. The
// pieces agree when the and of their attributes has a bit (all have it) or the and of their
// complements does (all lack it).
/// <summary>Quarto's rules: pieces on the board, and lines whose full pieces share an attribute.</summary>
/// <typeparam name="TShape">The board's shape and the pieces' attributes, such as <see cref="ClassicQuarto"/>.</typeparam>
public static class QuartoRules<TShape>
    where TShape : struct, IQuartoShape
{
    /// <summary>How many pieces there are: one for every combination of attributes.</summary>
    public static int PieceCount => 1 << TShape.Attributes;

    private static ulong AttributeMask => (ulong)PieceCount - 1;

    /// <summary>Reads the piece on a cell.</summary>
    /// <param name="board">The pieces, Attributes bits a cell.</param>
    /// <param name="cell">The cell.</param>
    /// <returns>The piece's attributes, read only where the cell is occupied.</returns>
    public static int PieceAt(ulong board, int cell) => (int)((board >> (cell * TShape.Attributes)) & AttributeMask);

    /// <summary>Puts a piece on a cell.</summary>
    /// <param name="board">The pieces, Attributes bits a cell.</param>
    /// <param name="cell">An empty cell.</param>
    /// <param name="piece">The piece.</param>
    /// <returns>The pieces with the piece on the cell.</returns>
    public static ulong Place(ulong board, int cell, int piece) => board | ((ulong)piece << (cell * TShape.Attributes));

    /// <summary>Finds whether some line is full of pieces that agree on an attribute.</summary>
    /// <param name="board">The pieces.</param>
    /// <param name="occupied">The occupied cells.</param>
    /// <returns>Whether the board holds a winning line.</returns>
    public static bool HasWinningLine(ulong board, ulong occupied)
    {
        var lines = MnkGame<TShape>.Lines;

        for (var line = 0; line < lines.Count; line++)
        {
            if (IsFullAndAgreed(board, occupied, lines.CellsOf(line)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsFullAndAgreed(ulong board, ulong occupied, ReadOnlySpan<int> cells)
    {
        var allHave = AttributeMask;
        var allLack = AttributeMask;

        foreach (var cell in cells)
        {
            if ((occupied & (1UL << cell)) == 0)
            {
                return false;
            }

            var piece = (ulong)PieceAt(board, cell);
            allHave &= piece;
            allLack &= ~piece & AttributeMask;
        }

        return (allHave | allLack) != 0;
    }
}
