using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The problem-minimal rectangle query (program S, rung 7): the cells kept as they are, a query the rectangle's cells
// combined one by one and an update one cell written - O(area) a query, O(1) an update, no preparation. What wins
// when the rectangles are small or the queries few.
/// <summary>A matrix whose rectangle totals are found by scanning the rectangle's cells.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
/// <typeparam name="TOperation">The abelian group the totals combine under.</typeparam>
public sealed class MatrixScan<Element, TOperation> : IPointAddRectangleQuery<Element>
    where TOperation : struct, IAbelianGroup<Element>
{
    private readonly Element[][] _cells;
    private readonly MatrixShape _shape;

    /// <inheritdoc/>
    public int RowCount => _shape.RowCount;

    /// <inheritdoc/>
    public int ColumnCount => _shape.ColumnCount;

    /// <summary>Copies the matrix.</summary>
    /// <param name="rows">The matrix, row by row.</param>
    /// <exception cref="ArgumentException">The rows differ in length.</exception>
    public MatrixScan(Element[][] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        _shape = MatrixShape.Of(rows);
        _cells = [.. rows.Select(row => (Element[])[.. row])];
    }

    /// <inheritdoc/>
    public Element Query(int top, int left, int bottom, int right)
    {
        _shape.ValidateRectangle(top, left, bottom, right);
        var total = TOperation.Identity;

        for (var row = top; row <= bottom; row++)
        {
            for (var column = left; column <= right; column++)
            {
                total = TOperation.Combine(total, _cells[row][column]);
            }
        }

        return total;
    }

    /// <inheritdoc/>
    public void Add(int row, int column, Element delta)
    {
        _shape.ValidateCell(row, column);
        _cells[row][column] = TOperation.Combine(_cells[row][column], delta);
    }
}
