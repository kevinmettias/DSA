using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Elimination needs nothing of its numbers but the operations of a field and a test for 0, so it is written once for any
// exact field: the residues modulo a prime, the fractions, or an extension of either. The residues have a faster version
// of their own in ModularLinearSystem. Floating-point numbers do not belong here, since there a sum that should be 0 is
// only small; LinearSystem and MatrixRank decide that by how large the terms were.
/// <summary>Gauss-Jordan elimination over an exact field, and what follows from it.</summary>
/// <typeparam name="TElement">The numbers.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public static class FieldElimination<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>Brings rows to reduced row echelon form, in place.</summary>
    /// <param name="rows">The rows, which are replaced; entries past the given columns are carried along.</param>
    /// <param name="columns">How many columns to look for pivots in.</param>
    /// <returns>The pivot column of each nonzero row, in ascending order.</returns>
    public static int[] Reduce(TElement[][] rows, int columns)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var pivots = new List<int>();

        for (var column = 0; column < columns && pivots.Count < rows.Length; column++)
        {
            var rank = pivots.Count;
            var pivot = Array.FindIndex(rows, rank, row => !IsZero(row[column]));

            if (pivot < 0)
            {
                continue;
            }

            (rows[rank], rows[pivot]) = (rows[pivot], rows[rank]);
            var inverse = TField.MultiplicativeInverse(rows[rank][column]);
            rows[rank] = [.. rows[rank].Select(entry => TField.Multiply(inverse, entry))];

            for (var other = 0; other < rows.Length; other++)
            {
                if (other != rank && !IsZero(rows[other][column]))
                {
                    var factor = TField.Invert(rows[other][column]);
                    rows[other] = [.. rows[other].Zip(rows[rank], (entry, above) => TField.Combine(entry, TField.Multiply(factor, above)))];
                }
            }

            pivots.Add(column);
        }

        return [.. pivots];
    }

    /// <summary>How many rows are independent.</summary>
    /// <param name="rows">The rows, all of one length.</param>
    /// <returns>The rank, which is 0 without rows.</returns>
    public static int Rank(IReadOnlyList<TElement[]> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return rows.Count == 0 ? 0 : Reduce([.. rows], rows[0].Length).Length;
    }

    /// <summary>A basis of the vectors that every row takes to 0.</summary>
    /// <param name="rows">The rows, each as long as the vectors.</param>
    /// <param name="columns">The length of the vectors.</param>
    /// <returns>One vector for each column without a pivot, with a 1 there and 0 in the other such columns.</returns>
    public static List<TElement[]> NullSpace(IReadOnlyList<TElement[]> rows, int columns)
    {
        ArgumentNullException.ThrowIfNull(rows);
        TElement[][] reduced = [.. rows];
        var pivots = Reduce(reduced, columns);
        var basis = new List<TElement[]>();

        foreach (var free in Enumerable.Range(0, columns).Except(pivots))
        {
            var vector = Enumerable.Repeat(TField.Identity, columns).ToArray();
            vector[free] = TField.One;

            for (var row = 0; row < pivots.Length; row++)
            {
                vector[pivots[row]] = TField.Invert(reduced[row][free]);
            }

            basis.Add(vector);
        }

        return basis;
    }

    /// <summary>Solves a system of linear equations.</summary>
    /// <param name="rows">The coefficients of each equation.</param>
    /// <param name="target">The right side of each equation.</param>
    /// <param name="columns">The number of unknowns.</param>
    /// <returns>The solution that is 0 in every column without a pivot, or null when there is none.</returns>
    public static TElement[]? Solve(IReadOnlyList<TElement[]> rows, IReadOnlyList<TElement> target, int columns)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(target);
        TElement[][] reduced = [.. rows.Zip(target, (row, right) => (TElement[])[.. row, right])];
        var pivots = Reduce(reduced, columns);

        if (reduced.Skip(pivots.Length).Any(row => !IsZero(row[columns])))
        {
            return null;
        }

        var solution = Enumerable.Repeat(TField.Identity, columns).ToArray();

        for (var row = 0; row < pivots.Length; row++)
        {
            solution[pivots[row]] = reduced[row][columns];
        }

        return solution;
    }

    private static bool IsZero(TElement value) => EqualityComparer<TElement>.Default.Equals(value, TField.Identity);
}
