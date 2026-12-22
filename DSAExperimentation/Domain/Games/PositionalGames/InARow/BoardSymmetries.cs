using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Domain.Games.PositionalGames.InARow;

// The symmetries of an m,n,k board under free placement (program S, R7): the square's dihedral group of eight when its
// columns equal its rows, the rectangle's four otherwise. Every winning line maps to a winning line under each, so a
// position's value, move count and outcome are the same in every image - the per-game laws the tests check. A move is
// the m-th open cell, so mapping one ranks the image cell among the image's open cells. For the whole board only: a
// board with holes keeps the symmetries its holes keep, which this witness does not compute.
/// <summary>The dihedral group of a full m,n,k board under free placement, acting on bit-mask positions.</summary>
/// <typeparam name="TShape">The board's columns and rows.</typeparam>
public readonly struct BoardSymmetries<TShape> : IPositionSymmetry<BitboardPosition>
    where TShape : struct, IMnkShape
{
    private static readonly BoardCellPermutations Group = BoardCellPermutations.Dihedral(TShape.Rows, TShape.Columns);

    /// <inheritdoc/>
    public static int Order => Group.Order;

    /// <inheritdoc/>
    public static BitboardPosition Apply(BitboardPosition state, int symmetry) => Group.Apply(state, symmetry);

    /// <inheritdoc/>
    public static int Inverse(int symmetry) => Group.Inverse(symmetry);

    /// <inheritdoc/>
    public static int MapMove(BitboardPosition state, int move, int symmetry) =>
        Group.MapMove<FreePlacement>(state, move, symmetry);

    /// <inheritdoc/>
    public static (BitboardPosition Canonical, int Symmetry) Canonicalize(BitboardPosition state) => Group.Canonicalize(state);
}
