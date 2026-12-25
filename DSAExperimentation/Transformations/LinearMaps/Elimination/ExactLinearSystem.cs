namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Where numbers are exact, an entry is 0 or it is not, so any row that is not 0 in a column can clear it, and the reduced
// echelon form answers every question about the rows. Numbers that round do not belong here, since there a sum that should
// be 0 is only small: LinearSystem and MatrixRank decide that by how large the terms were.
/// <summary>The rank, the null space and the solutions of linear equations in exact numbers.</summary>
/// <typeparam name="Element">The numbers.</typeparam>
/// <typeparam name="TArithmetic">Their arithmetic, which must be exact.</typeparam>
public static class ExactLinearSystem<Element, TArithmetic>
    where TArithmetic : struct, IEliminationArithmetic<Element>
{
    /// <summary>How many rows are independent.</summary>
    /// <param name="rows">The rows, all of one length.</param>
    /// <returns>The rank, which is 0 without rows.</returns>
    public static int Rank(IReadOnlyList<Element[]> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        return rows.Count == 0 ? 0 : Factor(CopyOf(rows), rows[0].Length).Rank;
    }

    /// <summary>Brings copies of the rows to reduced echelon form.</summary>
    /// <param name="rows">The rows; entries past the given columns are carried along.</param>
    /// <param name="columns">How many columns to look for pivots in.</param>
    /// <returns>The reduced rows, and the pivot's column in each that has one, in ascending order.</returns>
    public static (Element[][] Rows, IReadOnlyList<int> Pivots) Reduced(IReadOnlyList<Element[]> rows, int columns)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var reduced = CopyOf(rows);
        var pivots = Factor(reduced, columns).Pivots;
        GaussianElimination<Element, TArithmetic>.Reduce(reduced, pivots);

        return (reduced, pivots);
    }

    /// <summary>A basis of the vectors that every row takes to 0.</summary>
    /// <param name="rows">The rows, each as long as the vectors.</param>
    /// <param name="columns">The length of the vectors.</param>
    /// <returns>One vector for each column without a pivot, with a 1 there and 0 in the other such columns.</returns>
    public static List<Element[]> NullSpace(IReadOnlyList<Element[]> rows, int columns)
    {
        var (reduced, pivots) = Reduced(rows, columns);
        var basis = new List<Element[]>();

        foreach (var free in Enumerable.Range(0, columns).Except(pivots))
        {
            var vector = ZeroVector(columns);
            vector[free] = TArithmetic.One;

            for (var row = 0; row < pivots.Count; row++)
            {
                vector[pivots[row]] = TArithmetic.TakeAway(TArithmetic.Zero, TArithmetic.One, reduced[row][free]);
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
    public static Element[]? Solve(IReadOnlyList<Element[]> rows, IReadOnlyList<Element> target, int columns)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(target);
        var (reduced, pivots) = Reduced([.. rows.Zip(target, (row, right) => (Element[])[.. row, right])], columns);

        if (reduced.Skip(pivots.Count).Any(row => !TArithmetic.IsZero(row[columns])))
        {
            return null;
        }

        var solution = ZeroVector(columns);

        for (var row = 0; row < pivots.Count; row++)
        {
            solution[pivots[row]] = reduced[row][columns];
        }

        return solution;
    }

    private static RowEchelon Factor(Element[][] rows, int columns) =>
        GaussianElimination<Element, TArithmetic>.Factor(rows, columns, default(FirstPivot<Element, TArithmetic>));

    private static Element[][] CopyOf(IReadOnlyList<Element[]> rows) => [.. rows.Select(row => (Element[])row.Clone())];

    private static Element[] ZeroVector(int length)
    {
        var vector = new Element[length];
        Array.Fill(vector, TArithmetic.Zero);
        return vector;
    }
}
