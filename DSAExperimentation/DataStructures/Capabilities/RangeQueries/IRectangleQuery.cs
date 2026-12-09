namespace DSAExperimentation.DataStructures.Capabilities.RangeQueries;

// The range-query question in two dimensions (program S): a fixed matrix's combined value over an inclusive
// rectangle of rows and columns. Its implementations run from one-dimensional structures composed a row at a time
// to a dedicated two-dimensional table, and a scan of the cells; IPointAddRectangleQuery adds a point update.
/// <summary>A fixed matrix's combined value over any inclusive rectangle.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
public interface IRectangleQuery<Element>
{
    /// <summary>The number of rows.</summary>
    int RowCount { get; }

    /// <summary>The number of columns.</summary>
    int ColumnCount { get; }

    /// <summary>Combines every cell of an inclusive rectangle.</summary>
    /// <param name="top">The first row.</param>
    /// <param name="left">The first column.</param>
    /// <param name="bottom">The last row.</param>
    /// <param name="right">The last column.</param>
    /// <returns>The rectangle's combined value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The rectangle leaves the matrix or is inverted.</exception>
    Element Query(int top, int left, int bottom, int right);
}
