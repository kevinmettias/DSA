using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// In a triangular system each equation brings in one unknown, and the others in it are known by then. So the unknowns
// follow one another, first to last where the entries stand beneath the diagonal and last to first where they stand above.
//
// Where the entries are kept is up to the matrix that is read: a table, rows, or the transpose of either, which makes an
// upper triangle of a lower one. The diagonal is asked for apart from them, because a factorization may keep it elsewhere or
// know that it is 1. What stands on the other side of the diagonal is never read, so two triangles can share a table.
//
// Only as many equations are read as there are values, so a leading part of a larger triangle is solved in place.
//
// Complexity law: n(n - 1)/2 entries are read for n unknowns, and nothing is allocated.
/// <summary>Solves triangular systems, one unknown after the other.</summary>
/// <typeparam name="Element">The type of the entries.</typeparam>
/// <typeparam name="TArithmetic">The arithmetic on them, exact or rounded.</typeparam>
public static class TriangularSystem<Element, TArithmetic>
    where TArithmetic : struct, IEliminationArithmetic<Element>
{
    /// <summary>Solves a system whose entries stand on the diagonal and beneath it.</summary>
    /// <typeparam name="TEntries">How the matrix is held.</typeparam>
    /// <param name="entries">The matrix, whose diagonal holds no 0.</param>
    /// <param name="values">The right-hand sides, replaced by the unknowns.</param>
    public static void SolveLower<TEntries>(TEntries entries, Span<Element> values)
        where TEntries : struct, IWeightMatrix<Element> => SolveLower(entries, new DiagonalAmong<TEntries>(entries), values);

    /// <summary>Solves a system whose entries stand beneath a diagonal that is given apart from them.</summary>
    /// <typeparam name="TEntries">How the matrix is held.</typeparam>
    /// <typeparam name="TDiagonal">What stands on the diagonal.</typeparam>
    /// <param name="entries">The matrix, read beneath the diagonal alone.</param>
    /// <param name="diagonal">The diagonal.</param>
    /// <param name="values">The right-hand sides, replaced by the unknowns.</param>
    public static void SolveLower<TEntries, TDiagonal>(TEntries entries, TDiagonal diagonal, Span<Element> values)
        where TEntries : struct, IWeightMatrix<Element>
        where TDiagonal : struct, IDiagonal<Element>
    {
        for (var row = 0; row < values.Length; row++)
        {
            values[row] = diagonal.Undo(Rest(entries, values, row, 0, row), row);
        }
    }

    /// <summary>Solves a system whose entries stand on the diagonal and above it.</summary>
    /// <typeparam name="TEntries">How the matrix is held.</typeparam>
    /// <param name="entries">The matrix, whose diagonal holds no 0.</param>
    /// <param name="values">The right-hand sides, replaced by the unknowns.</param>
    public static void SolveUpper<TEntries>(TEntries entries, Span<Element> values)
        where TEntries : struct, IWeightMatrix<Element> => SolveUpper(entries, new DiagonalAmong<TEntries>(entries), values);

    /// <summary>Solves a system whose entries stand above a diagonal that is given apart from them.</summary>
    /// <typeparam name="TEntries">How the matrix is held.</typeparam>
    /// <typeparam name="TDiagonal">What stands on the diagonal.</typeparam>
    /// <param name="entries">The matrix, read above the diagonal alone.</param>
    /// <param name="diagonal">The diagonal.</param>
    /// <param name="values">The right-hand sides, replaced by the unknowns.</param>
    public static void SolveUpper<TEntries, TDiagonal>(TEntries entries, TDiagonal diagonal, Span<Element> values)
        where TEntries : struct, IWeightMatrix<Element>
        where TDiagonal : struct, IDiagonal<Element>
    {
        for (var row = values.Length - 1; row >= 0; row--)
        {
            values[row] = diagonal.Undo(Rest(entries, values, row, row + 1, values.Length), row);
        }
    }

    // What an equation leaves for its own unknown when those that are known are taken out.
    private static Element Rest<TEntries>(TEntries entries, ReadOnlySpan<Element> values, int row, int from, int to)
        where TEntries : struct, IWeightMatrix<Element>
    {
        var rest = values[row];

        for (var column = from; column < to; column++)
        {
            rest = TArithmetic.TakeAway(rest, entries.Weight(row, column), values[column]);
        }

        return rest;
    }

    private readonly struct DiagonalAmong<TEntries>(TEntries entries) : IDiagonal<Element>
        where TEntries : struct, IWeightMatrix<Element>
    {
        public Element Undo(Element value, int row) => TArithmetic.Divide(value, TArithmetic.DivisorFrom(entries.Weight(row, row)));
    }
}
