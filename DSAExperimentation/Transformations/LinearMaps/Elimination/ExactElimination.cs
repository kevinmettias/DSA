using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>Elimination over an exact field (<see cref="FieldElimination{TElement, TField}"/>).</summary>
/// <typeparam name="TElement">The numbers.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public readonly struct ExactElimination<TElement, TField> : IElimination<TElement>
    where TField : struct, IField<TElement>
{
    /// <inheritdoc/>
    public static TElement[]? Solve(TElement[,] matrix, IReadOnlyList<TElement> right)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        ArgumentNullException.ThrowIfNull(right);
        var size = right.Count;
        if (matrix.GetLength(0) != size || matrix.GetLength(1) != size)
        {
            throw new ArgumentException("There must be as many equations as unknowns and right-hand sides.", nameof(matrix));
        }

        TElement[][] rows =
        [
            .. right.Select((value, row) => (TElement[])[.. Enumerable.Range(0, size).Select(column => matrix[row, column]), value]),
        ];

        return FieldElimination<TElement, TField>.Reduce(rows, size).Length == size ? [.. rows.Select(row => row[size])] : null;
    }
}
