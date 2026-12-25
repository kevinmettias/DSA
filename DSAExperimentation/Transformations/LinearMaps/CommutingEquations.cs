using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs;

namespace DSAExperimentation.Transformations.LinearMaps;

// The maps X between two spaces that commute with an operator on each, XA = BX, are the solutions of linear equations:
// one for each entry of XA − BX, with the entries of X as unknowns, both numbered row after row. The entry (i, j) of XA
// takes the unknowns of X's row i, weighted by A's column j, and that of BX the unknowns of X's column j, weighted by
// B's row i. (In tensor products the matrix is I ⊗ Aᵀ − B ⊗ I.)
//
// Maps that commute with several operators at once solve the equations of all. With one space and one set of operators
// they are its commutant, which is only the multiples of the identity where the set is irreducible.
/// <summary>The linear equations of the matrices X with X·source = target·X, computed when they are read.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TRing">Their ring.</typeparam>
/// <param name="source">The square matrix that acts before X.</param>
/// <param name="target">The square matrix that acts after X.</param>
public readonly struct CommutingEquations<TElement, TRing>(TElement[][] source, TElement[][] target) : IWeightMatrix<TElement>
    where TRing : struct, IRing<TElement>
{
    /// <summary>One equation for each entry of X.</summary>
    public int SourceCount => target.Length * source.Length;

    /// <summary>One unknown for each entry of X.</summary>
    public int TargetCount => target.Length * source.Length;

    /// <inheritdoc/>
    public TElement Weight(int from, int to)
    {
        var (row, column) = Math.DivRem(from, source.Length);
        var (unknownRow, unknownColumn) = Math.DivRem(to, source.Length);
        var before = unknownRow == row ? source[unknownColumn][column] : TRing.Identity;
        var after = unknownColumn == column ? target[row][unknownRow] : TRing.Identity;

        return TRing.Combine(before, TRing.Invert(after));
    }
}
