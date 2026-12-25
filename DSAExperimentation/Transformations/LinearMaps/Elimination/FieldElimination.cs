using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// Elimination needs nothing of its numbers but the operations of a field and a test for 0, so ExactLinearSystem has it once
// for any exact field: the residues modulo a prime, the fractions, or an extension of either. These are its answers under
// the field's own operations.
/// <summary>Elimination over an exact field, and what follows from it.</summary>
/// <typeparam name="TElement">The numbers.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public static class FieldElimination<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>Brings rows to reduced row echelon form.</summary>
    /// <param name="rows">The rows, each of which is replaced by a new one; entries past the given columns are carried along.</param>
    /// <param name="columns">How many columns to look for pivots in.</param>
    /// <returns>The pivot column of each nonzero row, in ascending order.</returns>
    public static int[] Reduce(TElement[][] rows, int columns)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var (reduced, pivots) = ExactLinearSystem<TElement, FieldArithmetic<TElement, TField>>.Reduced(rows, columns);
        reduced.CopyTo(rows, 0);

        return [.. pivots];
    }

    /// <summary>How many rows are independent.</summary>
    /// <param name="rows">The rows, all of one length.</param>
    /// <returns>The rank, which is 0 without rows.</returns>
    public static int Rank(IReadOnlyList<TElement[]> rows) => ExactLinearSystem<TElement, FieldArithmetic<TElement, TField>>.Rank(rows);

    /// <summary>A basis of the vectors that every row takes to 0.</summary>
    /// <param name="rows">The rows, each as long as the vectors.</param>
    /// <param name="columns">The length of the vectors.</param>
    /// <returns>One vector for each column without a pivot, with a 1 there and 0 in the other such columns.</returns>
    public static List<TElement[]> NullSpace(IReadOnlyList<TElement[]> rows, int columns) =>
        ExactLinearSystem<TElement, FieldArithmetic<TElement, TField>>.NullSpace(rows, columns);

    /// <summary>Solves a system of linear equations.</summary>
    /// <param name="rows">The coefficients of each equation.</param>
    /// <param name="target">The right side of each equation.</param>
    /// <param name="columns">The number of unknowns.</param>
    /// <returns>The solution that is 0 in every column without a pivot, or null when there is none.</returns>
    public static TElement[]? Solve(IReadOnlyList<TElement[]> rows, IReadOnlyList<TElement> target, int columns) =>
        ExactLinearSystem<TElement, FieldArithmetic<TElement, TField>>.Solve(rows, target, columns);
}
