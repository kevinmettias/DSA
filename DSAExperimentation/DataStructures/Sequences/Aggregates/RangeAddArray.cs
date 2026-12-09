using System.Numerics;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.DataStructures.Sequences.Aggregates;

// The problem-minimal range-add, range-sum structure (program S, rung 7; IRangeAddRangeQuery): the values kept as
// they are, a range add written to each element and a range sum read from each - O(length) both ways, no
// preparation and no second array. What wins when the ranges are short.
/// <summary>Range additions and range sums over a plain array, each touching every element of its range.</summary>
/// <typeparam name="Element">The numeric element type.</typeparam>
public sealed class RangeAddArray<Element> : IRangeAddRangeQuery<Element>
    where Element : INumber<Element>
{
    private const string RangeOutOfBoundsMessage = "Range was outside the bounds of the range-add array, or left exceeded right.";

    private readonly Element[] _values;

    /// <inheritdoc/>
    public int Count => _values.Length;

    /// <summary>Builds an array of zeros.</summary>
    /// <param name="count">The sequence's length.</param>
    public RangeAddArray(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        _values = new Element[count];
        Array.Fill(_values, Element.Zero);
    }

    /// <inheritdoc/>
    public void RangeAdd(int left, int right, Element delta)
    {
        RangeBounds.ValidateRange(left, right, Count, RangeOutOfBoundsMessage);

        for (var index = left; index <= right; index++)
        {
            _values[index] += delta;
        }
    }

    /// <inheritdoc/>
    public Element Query(int left, int right)
    {
        RangeBounds.ValidateRange(left, right, Count, RangeOutOfBoundsMessage);
        var sum = Element.Zero;

        for (var index = left; index <= right; index++)
        {
            sum += _values[index];
        }

        return sum;
    }
}
