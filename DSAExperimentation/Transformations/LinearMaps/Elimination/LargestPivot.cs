using System.Numerics;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Partial pivoting. With the largest entry as the divisor no multiplier is above 1, so a row does not grow by more than the
// row taken away from it, and in practice the rounding stays that of the coefficients. A NaN is chosen at once: passed
// over, it would leave an answer that looks like a number.
/// <summary>The row with the column's largest entry, for numbers that round.</summary>
/// <typeparam name="Element">A floating-point type.</typeparam>
public readonly struct LargestPivot<Element> : IPivotRule<Element>
    where Element : IFloatingPointIeee754<Element>
{
    /// <inheritdoc/>
    public int? RowIn(Element[][] rows, int from, int column)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var (chosen, largest) = ((int?)null, Element.Zero);

        for (var row = from; row < rows.Length; row++)
        {
            var size = Element.Abs(rows[row][column]);

            if (Element.IsNaN(size))
            {
                return row;
            }

            if (size > largest)
            {
                (chosen, largest) = (row, size);
            }
        }

        return chosen;
    }
}
