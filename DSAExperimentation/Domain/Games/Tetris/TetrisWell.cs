using DSAExperimentation.Relations.Graphs.Grids;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Relations.Spaces.Lattices.Polyforms;

namespace DSAExperimentation.Domain.Games.Tetris;

// Tetris's well (Pajitnov, 1984), for pieces of any polyomino set: the seven tetrominoes of the
// classic game (Mathematics/Polyominoes' Tetrominoes), or pentominoes for its five-cell variants. A
// well is columns wide and rows deep, row 0 at the top as the grid numbers rows, each row a bit mask
// of its filled columns, so at most 64 columns. A piece is placed by the top-left corner of the box
// around its cells; it falls straight down until a cell below it is filled or it reaches the floor,
// locks there, and every row it fills vanishes, the rows above moving down. A piece that does not fit
// where it enters, at the top, ends the game. How a piece turns on its way down is a rotation system's
// to say (IRotationSystem), and a piece turned or slid into place locks wherever it rests (Lock).
/// <summary>Tetris's well: where a piece lands, locking it, and clearing the rows it fills.</summary>
public sealed class TetrisWell
{
    private const int MostColumns = 64;
    private const int StandardColumns = 10;
    private const int StandardRows = 20;

    private readonly ulong[] _rows;
    private readonly ulong _fullRow;

    /// <summary>Makes an empty well.</summary>
    /// <param name="columns">The well's width, from 1 to 64.</param>
    /// <param name="rows">The well's depth, one or more.</param>
    public TetrisWell(int columns, int rows)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(columns, MostColumns);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        Columns = columns;
        _rows = new ulong[rows];
        _fullRow = columns == MostColumns ? ulong.MaxValue : (1UL << columns) - 1;
    }

    /// <summary>The well's width.</summary>
    public int Columns { get; }

    /// <summary>The well's depth.</summary>
    public int Rows => _rows.Length;

    /// <summary>Makes the standard well: ten columns by twenty rows.</summary>
    /// <returns>An empty standard well.</returns>
    public static TetrisWell Standard() => new(StandardColumns, StandardRows);

    /// <summary>Finds whether a cell is filled.</summary>
    /// <param name="row">The row, from 0 at the top.</param>
    /// <param name="column">The column, from 0 at the left.</param>
    /// <returns>Whether the cell holds a locked square.</returns>
    public bool IsFilled(int row, int column) => ((_rows[row] >> column) & 1) != 0;

    /// <summary>Finds whether a piece fits with its box's top-left corner on a cell.</summary>
    /// <param name="piece">The piece in its current orientation.</param>
    /// <param name="row">The box's top row.</param>
    /// <param name="column">The box's left column.</param>
    /// <returns>Whether every cell of the piece lies inside the well on an empty cell.</returns>
    public bool Fits(Polyform<GridStep, SquareCells> piece, int row, int column)
    {
        foreach (var (cellRow, cellColumn) in CellsOf(piece, row, column))
        {
            var inside = (uint)cellRow < (uint)Rows && (uint)cellColumn < (uint)Columns;

            if (!inside || IsFilled(cellRow, cellColumn))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Finds the row a piece dropped down a column comes to rest in.</summary>
    /// <param name="piece">The piece in its current orientation.</param>
    /// <param name="column">The box's left column.</param>
    /// <returns>The box's top row where it lands, or -1 when it does not fit at the top.</returns>
    public int LandingRow(Polyform<GridStep, SquareCells> piece, int column)
    {
        if (!Fits(piece, 0, column))
        {
            return -1;
        }

        var row = 0;

        while (Fits(piece, row + 1, column))
        {
            row++;
        }

        return row;
    }

    /// <summary>Drops a piece down a column, locks it, and clears the rows it fills.</summary>
    /// <param name="piece">The piece in its current orientation.</param>
    /// <param name="column">The box's left column.</param>
    /// <returns>How many rows vanished, from 0, or -1 when the piece does not fit at the top and the game is over.</returns>
    public int Drop(Polyform<GridStep, SquareCells> piece, int column)
    {
        var row = LandingRow(piece, column);

        return row < 0 ? -1 : Lock(piece, row, column);
    }

    /// <summary>Locks a piece where it stands and clears the rows it fills.</summary>
    /// <param name="piece">The piece in its current orientation.</param>
    /// <param name="row">The box's top row.</param>
    /// <param name="column">The box's left column.</param>
    /// <returns>How many rows vanished, from 0.</returns>
    /// <exception cref="ArgumentException">The piece does not fit there.</exception>
    public int Lock(Polyform<GridStep, SquareCells> piece, int row, int column)
    {
        if (!Fits(piece, row, column))
        {
            throw new ArgumentException("The piece does not fit there.", nameof(piece));
        }

        foreach (var (cellRow, cellColumn) in CellsOf(piece, row, column))
        {
            _rows[cellRow] |= 1UL << cellColumn;
        }

        return ClearFullRows();
    }

    /// <summary>Reads a row's filled cells.</summary>
    /// <param name="row">The row, from 0 at the top.</param>
    /// <returns>The filled columns as a bit mask, bit c for column c.</returns>
    public ulong FilledColumns(int row) => _rows[row];

    /// <summary>Makes a well with the same cells filled, for trying a placement out.</summary>
    /// <returns>The copy; neither changes with the other.</returns>
    public TetrisWell Copy()
    {
        var copy = new TetrisWell(Columns, Rows);
        _rows.CopyTo(copy._rows, 0);
        return copy;
    }

    // Removes every full row, moving the rows above down, and returns how many went.
    private int ClearFullRows()
    {
        var kept = _rows.Where(row => row != _fullRow).ToArray();
        var cleared = _rows.Length - kept.Length;

        Array.Clear(_rows, 0, cleared);
        kept.CopyTo(_rows, cleared);
        return cleared;
    }

    // The piece's cells with its box's top-left corner on the given cell.
    private static IEnumerable<GridCell> CellsOf(Polyform<GridStep, SquareCells> piece, int row, int column)
    {
        var cells = piece.Cells;
        var top = cells.Min(cell => cell.DeltaRow);
        var left = cells.Min(cell => cell.DeltaCol);

        foreach (var cell in cells)
        {
            yield return new GridCell(row - top, column - left) + cell;
        }
    }
}
