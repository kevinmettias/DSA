namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>The first row that is not 0 in the column, which serves as well as any other where numbers are exact.</summary>
/// <typeparam name="Element">The numbers.</typeparam>
/// <typeparam name="TArithmetic">Their arithmetic, which knows 0.</typeparam>
public readonly struct FirstPivot<Element, TArithmetic> : IPivotRule<Element>
    where TArithmetic : struct, IEliminationArithmetic<Element>
{
    /// <inheritdoc/>
    public int? RowIn(Element[][] rows, int from, int column)
    {
        ArgumentNullException.ThrowIfNull(rows);

        for (var row = from; row < rows.Length; row++)
        {
            if (!TArithmetic.IsZero(rows[row][column]))
            {
                return row;
            }
        }

        return null;
    }
}
