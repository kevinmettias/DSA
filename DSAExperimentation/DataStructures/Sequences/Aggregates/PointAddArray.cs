using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The problem-minimal point-add range query (program S, rung 7; IPointAddRangeQuery): the values kept as they are, an
// addition one combine and a range every value combined - O(1) and O(length), no preparation and no totals. What
// wins when the ranges are short or the queries rare.
/// <summary>Point additions and range queries over a plain array.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOperation">The monoid the values combine under.</typeparam>
public sealed class PointAddArray<Element, TOperation> : IPointAddRangeQuery<Element>
    where TOperation : struct, ICommutativeMonoid<Element>
{
    private const string IndexOutOfBoundsMessage = "Index was outside the bounds of the point-add array.";
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the point-add array, or left exceeded right.";

    private readonly Element[] _values;

    /// <inheritdoc/>
    public int Count => _values.Length;

    /// <summary>Copies the values.</summary>
    /// <param name="initial">The values, in index order.</param>
    public PointAddArray(IReadOnlyList<Element> initial)
    {
        ArgumentNullException.ThrowIfNull(initial);
        _values = [.. initial];
    }

    /// <inheritdoc/>
    public void Add(int index, Element delta)
    {
        RangeBounds.ValidateIndex(index, _values.Length, IndexOutOfBoundsMessage);
        _values[index] = TOperation.Combine(_values[index], delta);
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, _values.Length, RangeOutOfBoundsMessage);
        var total = TOperation.Identity;

        for (var index = left; index <= right; index++)
        {
            total = TOperation.Combine(total, _values[index]);
        }

        return total;
    }
}
