using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The two-dimensional Fenwick tree (program S; the dedicated dynamic arm of IPointAddRectangleQuery): one table
// whose cell (i, j) covers the block of rows and columns its two indices' lowest set bits span, so a prefix total
// and an update each walk O(log rows) rows of O(log columns) columns, and a rectangle is four prefix totals by
// inclusion and exclusion - the dedicated form of what RowFenwickTrees composes a row at a time.
/// <summary>A matrix's rectangle totals under point updates, in one two-dimensional Fenwick tree.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
/// <typeparam name="TOperation">The abelian group the totals combine under.</typeparam>
public sealed class MatrixFenwickTree<Element, TOperation> : IPointAddRectangleQuery<Element>
    where TOperation : struct, IAbelianGroup<Element>
{
    private readonly Element[,] _nodes;
    private readonly MatrixShape _shape;

    /// <inheritdoc/>
    public int RowCount => _shape.RowCount;

    /// <inheritdoc/>
    public int ColumnCount => _shape.ColumnCount;

    /// <summary>Builds the tree from a matrix by adding each cell.</summary>
    /// <param name="rows">The matrix, row by row.</param>
    /// <exception cref="ArgumentException">The rows differ in length.</exception>
    public MatrixFenwickTree(Element[][] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        _shape = MatrixShape.Of(rows);
        _nodes = new Element[RowCount + 1, ColumnCount + 1];
        Fill(rows);
    }

    /// <inheritdoc/>
    public Element Query(int top, int left, int bottom, int right)
    {
        _shape.ValidateRectangle(top, left, bottom, right);
        var bottomRight = TotalBefore(bottom + 1, right + 1);
        var aboveLeft = TotalBefore(top, left);
        var above = TotalBefore(top, right + 1);
        var leftOf = TotalBefore(bottom + 1, left);
        var whole = TOperation.Combine(bottomRight, aboveLeft);
        var strips = TOperation.Combine(above, leftOf);

        return TOperation.Combine(whole, TOperation.Invert(strips));
    }

    // The total of the rows above rowEnd and the columns left of columnEnd.
    private Element TotalBefore(int rowEnd, int columnEnd)
    {
        var total = TOperation.Identity;

        for (var i = rowEnd; i > 0; i -= i & -i)
        {
            for (var j = columnEnd; j > 0; j -= j & -j)
            {
                total = TOperation.Combine(total, _nodes[i, j]);
            }
        }

        return total;
    }

    /// <inheritdoc/>
    public void Add(int row, int column, Element delta)
    {
        _shape.ValidateCell(row, column);

        for (var i = row + 1; i <= RowCount; i += i & -i)
        {
            for (var j = column + 1; j <= ColumnCount; j += j & -j)
            {
                _nodes[i, j] = TOperation.Combine(_nodes[i, j], delta);
            }
        }
    }

    // Every node starts at the identity, then each cell is added.
    private void Fill(Element[][] rows)
    {
        for (var i = 0; i <= RowCount; i++)
        {
            for (var j = 0; j <= ColumnCount; j++)
            {
                _nodes[i, j] = TOperation.Identity;
            }
        }

        for (var row = 0; row < RowCount; row++)
        {
            for (var column = 0; column < ColumnCount; column++)
            {
                Add(row, column, rows[row][column]);
            }
        }
    }
}
