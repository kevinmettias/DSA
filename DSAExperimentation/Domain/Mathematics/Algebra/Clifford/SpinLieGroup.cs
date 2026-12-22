using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Clifford;

// The Spin(2) classical witness for U13's matrix Lie group contract: its Lie algebra is the same
// one-dimensional rotation algebra as SO(2), with the single generator J and zero structure constants.
/// <summary>The Spin(2) matrix Lie group's one-dimensional Lie algebra.</summary>
public readonly struct Spin2MatrixLieGroup<TField> : IMatrixLieGroup<TField>
    where TField : struct, IField<long>
{
    private static readonly long[][] BasisMatrices = [[0, TField.Invert(TField.One), TField.One, 0]];
    private static readonly long[][][] Constants = MatrixLieAlgebra<TField>.ZeroStructureConstants(1);

    /// <inheritdoc/>
    public static int MatrixSize => 2;

    /// <inheritdoc/>
    public static long[][] Basis => BasisMatrices;

    /// <inheritdoc/>
    public static long[][][] StructureConstants => Constants;
}
