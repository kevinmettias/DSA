using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow;

// What gravity leaves of an m,n,k board's symmetries (program S, R7): the reflection across the vertical middle line,
// (row, column) to (row, Columns - 1 - column), and the identity. A turn or a reflection across a horizontal line would
// move pieces off the floor, so the group has two symmetries. The choices are the top row's open cells, which the
// reflection maps to top-row cells, so a move - the m-th open column - maps to the image column's rank among the image's
// open columns. For the whole board only, as BoardSymmetries is.
/// <summary>The mirror symmetry of a full m,n,k board under gravity, acting on bit-mask positions.</summary>
/// <typeparam name="TShape">The board's columns and rows.</typeparam>
public readonly struct GravityMirror<TShape> : IPositionSymmetry<BitboardPosition>
    where TShape : struct, IMnkShape
{
    private static readonly BoardCellPermutations Group = BoardCellPermutations.Mirror(TShape.Rows, TShape.Columns);

    /// <inheritdoc/>
    public static int Order => Group.Order;

    /// <inheritdoc/>
    public static BitboardPosition Apply(BitboardPosition state, int symmetry) => Group.Apply(state, symmetry);

    /// <inheritdoc/>
    public static int Inverse(int symmetry) => Group.Inverse(symmetry);

    /// <inheritdoc/>
    public static int MapMove(BitboardPosition state, int move, int symmetry) =>
        Group.MapMove<Gravity<TShape>>(state, move, symmetry);

    /// <inheritdoc/>
    public static (BitboardPosition Canonical, int Symmetry) Canonicalize(BitboardPosition state) => Group.Canonicalize(state);
}
