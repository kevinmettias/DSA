using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The rectangle query composed from one-dimensional prefix sums (program S; the composed static arm of
// IRectangleQuery): one PrefixSums per row, a rectangle the rows' range totals combined - O(rows) a query where the
// dedicated MatrixPrefixSums takes O(1), the price of reusing the one-dimensional structure instead of extending
// its inclusion-exclusion to two.
//
// Its specialization record: replaces RowRangeQueries<Element, TOperation, PrefixSums<Element, TOperation>> under
// IRectangleQuery; binds the row type, so each row's query is a direct call to a sealed class instead of one
// through a type argument whose reference-type instantiations share code; keeps the algebra and the
// decomposition; removed operations: the row builder's delegate call per row; resource change: none in storage;
// proof obligation: the contract suite both run.
/// <summary>A matrix's rectangle totals, composed from one prefix-sum array per row.</summary>
/// <typeparam name="Element">The value each cell holds.</typeparam>
/// <typeparam name="TOperation">The abelian group the totals combine under.</typeparam>
public sealed class RowPrefixSums<Element, TOperation> : IRectangleQuery<Element>
    where TOperation : struct, IAbelianGroup<Element>
{
    private readonly PrefixSums<Element, TOperation>[] _rows;
    private readonly MatrixShape _shape;

    /// <inheritdoc/>
    public int RowCount => _shape.RowCount;

    /// <inheritdoc/>
    public int ColumnCount => _shape.ColumnCount;

    /// <summary>Builds one prefix-sum array per row.</summary>
    /// <param name="rows">The matrix, row by row.</param>
    /// <exception cref="ArgumentException">The rows differ in length.</exception>
    public RowPrefixSums(Element[][] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        _shape = MatrixShape.Of(rows);
        _rows = [.. rows.Select(row => new PrefixSums<Element, TOperation>(row))];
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
}
