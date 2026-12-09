using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

// The dynamic rectangle query composed from one-dimensional Fenwick trees (program S; the composed dynamic arm of
// IPointAddRectangleQuery): one FenwickTree per row, a query the rows' range totals combined and an update one
// row's tree - O(rows log columns) a query and O(log columns) an update, against the two-dimensional tree's
// O(log rows log columns) for both.
//
// Its specialization record: replaces RowPointAddRangeQueries<Element, TOperation, FenwickTree<Element,
// TOperation>> under IPointAddRectangleQuery; binds the row type and removes the forwarding to RowRangeQueries,
// so a query and an update each reach the row's sealed tree directly; keeps the algebra and the decomposition;
// resource change: one object fewer; proof obligation: the contract suite both run.
/// <summary>A matrix's rectangle totals under point updates, composed from one Fenwick tree per row.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
/// <typeparam name="TOperation">The abelian group the totals combine under.</typeparam>
public sealed class RowFenwickTrees<Element, TOperation> : IPointAddRectangleQuery<Element>
    where TOperation : struct, IAbelianGroup<Element>
{
    private readonly FenwickTree<Element, TOperation>[] _rows;
    private readonly MatrixShape _shape;

    /// <inheritdoc/>
    public int RowCount => _shape.RowCount;

    /// <inheritdoc/>
    public int ColumnCount => _shape.ColumnCount;

    /// <summary>Builds one Fenwick tree per row.</summary>
    /// <param name="rows">The matrix, row by row.</param>
    /// <exception cref="ArgumentException">The rows differ in length.</exception>
    public RowFenwickTrees(Element[][] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        _shape = MatrixShape.Of(rows);
        _rows = [.. rows.Select(row => new FenwickTree<Element, TOperation>(row))];
    }

    /// <inheritdoc/>
    public Element Query(int top, int left, int bottom, int right)
    {
        _shape.ValidateRectangle(top, left, bottom, right);
        var total = TOperation.Identity;

        for (var row = top; row <= bottom; row++)
        {
            var rowTotal = _rows[row].Query(left, right);
            total = TOperation.Combine(total, rowTotal);
        }

        return total;
    }

    /// <inheritdoc/>
    public void Add(int row, int column, Element delta)
    {
        _shape.ValidateCell(row, column);
        _rows[row].Add(column, delta);
    }
}
