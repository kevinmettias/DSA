using System.Numerics;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Complete pivoting. Each pivot is the largest entry of everything not cleared yet, so once it is no larger than the noise,
// everything left is noise, and the pivots before it count the independent rows.
/// <summary>The largest entry left in the matrix, its column brought to the front, while it is above some noise.</summary>
/// <typeparam name="Element">A floating-point type.</typeparam>
/// <param name="noise">The largest size that counts as 0.</param>
public readonly struct LargestRemainingPivot<Element>(Element noise) : IPivotRule<Element>
    where Element : IFloatingPointIeee754<Element>
{
    private readonly Element _noise = noise;

    /// <inheritdoc/>
    public int? RowIn(Element[][] rows, int from, int column)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var (chosen, front, largest) = ((int?)null, column, _noise);

        for (var row = from; row < rows.Length; row++)
        {
            for (var candidate = column; candidate < rows[row].Length; candidate++)
            {
                var size = Element.Abs(rows[row][candidate]);

                if (size > largest)
                {
                    (chosen, front, largest) = (row, candidate, size);
                }
            }
        }

        if (front != column)
        {
            foreach (var row in rows)
            {
                (row[column], row[front]) = (row[front], row[column]);
            }
        }

        return chosen;
    }
}
