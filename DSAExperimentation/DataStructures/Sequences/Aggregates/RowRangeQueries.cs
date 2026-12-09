using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The general rectangle query (program S; the injected arm of IRectangleQuery): any one-dimensional range query
// per row, its type a type argument and its construction a function, and a rectangle the rows' range totals
// combined under a monoid. It asks no more of the algebra than combining in row order, so rows of sparse tables
// over Minimum answer rectangle minimums, which no group-bound arm can. RowPrefixSums is its specialization
// over prefix sums.
/// <summary>A matrix's rectangle totals, composed from any one-dimensional range query per row.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
/// <typeparam name="TOperation">The monoid the rows' totals combine under.</typeparam>
/// <typeparam name="TRow">The range query each row is built into.</typeparam>
public sealed class RowRangeQueries<Element, TOperation, TRow> : IRectangleQuery<Element>
    where TOperation : struct, IMonoid<Element>
    where TRow : IRangeQuery<Element>
{
    private readonly TRow[] _rows;

    /// <inheritdoc/>
    public int RowCount => Shape.RowCount;

    /// <inheritdoc/>
    public int ColumnCount => Shape.ColumnCount;

    // The matrix's shape, which RowPointAddRangeQueries checks its cells against.
    internal MatrixShape Shape { get; }

    /// <summary>Builds each row into its range query.</summary>
    /// <param name="rows">The matrix, row by row.</param>
    /// <param name="buildRow">Builds one row's range query from its cells.</param>
    /// <exception cref="ArgumentException">The rows differ in length.</exception>
    public RowRangeQueries(Element[][] rows, Func<Element[], TRow> buildRow)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(buildRow);
        Shape = MatrixShape.Of(rows);
        _rows = [.. rows.Select(buildRow)];
    }

    // The rows already built, for RowPointAddRangeQueries, which shares them to update a row in place.
    internal RowRangeQueries(TRow[] rows, MatrixShape shape)
    {
        _rows = rows;
        Shape = shape;
    }

    /// <inheritdoc/>
    public Element Query(int top, int left, int bottom, int right)
    {
        Shape.ValidateRectangle(top, left, bottom, right);
        var total = TOperation.Identity;

        for (var row = top; row <= bottom; row++)
        {
            var rowTotal = _rows[row].Query(left, right);
            total = TOperation.Combine(total, rowTotal);
        }

        return total;
    }
}
