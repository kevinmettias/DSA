using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The shape every rectangle query shares (program S): a matrix's row and column counts, read from a jagged matrix
// that is refused when ragged, and the checks of a rectangle and of a cell against them.
internal readonly record struct MatrixShape(int RowCount, int ColumnCount)
{
    // The matrix's shape: no rows is the empty shape, and a ragged matrix is refused.
    public static MatrixShape Of<Element>(Element[][] rows)
    {
        if (rows.Length == 0)
        {
            return new(0, 0);
        }

        var columnCount = rows[0].Length;

        if (rows.Any(row => row.Length != columnCount))
        {
            throw new ArgumentException(RectangleQueryConstants.RaggedRowsMessage, nameof(rows));
        }

        return new(rows.Length, columnCount);
    }

    public void ValidateRectangle(int top, int left, int bottom, int right)
    {
        RangeBounds.ValidateRange(top, bottom, RowCount, RectangleQueryConstants.RectangleMessage);
        RangeBounds.ValidateRange(left, right, ColumnCount, RectangleQueryConstants.RectangleMessage);
    }

    public void ValidateCell(int row, int column)
    {
        RangeBounds.ValidateIndex(row, RowCount, RectangleQueryConstants.CellMessage);
        RangeBounds.ValidateIndex(column, ColumnCount, RectangleQueryConstants.CellMessage);
    }
}
