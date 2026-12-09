using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The general dynamic rectangle query (program S; the injected arm of IPointAddRectangleQuery): any
// one-dimensional point-add range query per row, a rectangle answered by the RowRangeQueries over the same rows
// and an update made in its row's structure. A class cannot implement IPointAddRectangleQuery only when its row
// type can add, so this configuration declares it and forwards the query; the forwarding is part of the arm's
// measured cost. RowFenwickTrees is its specialization over Fenwick trees.
/// <summary>A matrix's rectangle totals under point updates, composed from any point-add range query per row.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
/// <typeparam name="TOperation">The monoid the rows' totals combine under.</typeparam>
/// <typeparam name="TRow">The point-add range query each row is built into.</typeparam>
public sealed class RowPointAddRangeQueries<Element, TOperation, TRow> : IPointAddRectangleQuery<Element>
    where TOperation : struct, IMonoid<Element>
    where TRow : IPointAddRangeQuery<Element>
{
    private readonly TRow[] _rows;
    private readonly RowRangeQueries<Element, TOperation, TRow> _rectangles;

    /// <inheritdoc/>
    public int RowCount => _rectangles.RowCount;

    /// <inheritdoc/>
    public int ColumnCount => _rectangles.ColumnCount;

    /// <summary>Builds each row into its point-add range query.</summary>
    /// <param name="rows">The matrix, row by row.</param>
    /// <param name="buildRow">Builds one row's range query from its cells.</param>
    /// <exception cref="ArgumentException">The rows differ in length.</exception>
    public RowPointAddRangeQueries(Element[][] rows, Func<Element[], TRow> buildRow)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(buildRow);
        var shape = MatrixShape.Of(rows);
        TRow[] built = [.. rows.Select(buildRow)];
        _rows = built;
        _rectangles = new(built, shape);
    }

    /// <inheritdoc/>
    public Element Query(int top, int left, int bottom, int right) => _rectangles.Query(top, left, bottom, right);

    /// <inheritdoc/>
    public void Add(int row, int column, Element delta)
    {
        _rectangles.Shape.ValidateCell(row, column);
        _rows[row].Add(column, delta);
    }
}
