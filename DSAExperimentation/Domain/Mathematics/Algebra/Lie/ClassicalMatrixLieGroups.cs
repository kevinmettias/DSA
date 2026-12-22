using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Lie;

// The four classical 2 by 2 matrix Lie groups' finite Lie algebras over a field: GL2 has the full
// four-dimensional E_ij basis; SO2 is the one-dimensional rotation algebra; SU2 and Sp2 have the
// three-dimensional sl2 basis (E01, E10, E00-E11) and share its brackets. Structure constants are
// stated for the four classical 2 by 2 Lie algebras over a field witness.
/// <summary>The GL_2 matrix Lie group's Lie algebra over a field witness.</summary>
public readonly struct Gl2MatrixLieGroup<TField> : IMatrixLieGroup<TField>
    where TField : struct, IField<long>
{
    private static readonly long[][] BasisMatrices =
    [
        [1, 0, 0, 0],
        [0, 1, 0, 0],
        [0, 0, 1, 0],
        [0, 0, 0, 1],
    ];

    private static readonly long[][][] Constants = BuildConstants();

    private static long[][][] BuildConstants()
    {
        var constants = MatrixLieAlgebra<TField>.ZeroStructureConstants(4);
        var one = TField.One;
        var minusOne = TField.Invert(one);

        constants[0][1][1] = one;
        constants[0][2][2] = minusOne;
        constants[1][0][1] = minusOne;
        constants[1][2][0] = one;
        constants[1][2][3] = minusOne;
        constants[1][3][1] = one;
        constants[2][0][2] = one;
        constants[2][1][0] = minusOne;
        constants[2][1][3] = one;
        constants[2][3][2] = minusOne;
        constants[3][1][1] = minusOne;
        constants[3][2][2] = one;
        return constants;
    }

    /// <inheritdoc/>
    public static int MatrixSize => 2;

    /// <inheritdoc/>
    public static long[][] Basis => BasisMatrices;

    /// <inheritdoc/>
    public static long[][][] StructureConstants => Constants;
}

/// <summary>The SO_2 matrix Lie group's one-dimensional rotation algebra.</summary>
public readonly struct So2MatrixLieGroup<TField> : IMatrixLieGroup<TField>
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

/// <summary>The SU_2 matrix Lie group's sl_2 Lie algebra.</summary>
public readonly struct Su2MatrixLieGroup<TField> : IMatrixLieGroup<TField>
    where TField : struct, IField<long>
{
    private static readonly long[][] BasisMatrices =
    [
        [0, 1, 0, 0],
        [0, 0, 1, 0],
        [1, 0, 0, TField.Invert(TField.One)],
    ];

    private static readonly long[][][] Constants = BuildSl2Constants();

    private static long[][][] BuildSl2Constants()
    {
        var constants = MatrixLieAlgebra<TField>.ZeroStructureConstants(3);
        var one = TField.One;
        var minusOne = TField.Invert(one);
        var two = TField.Combine(one, one);
        var minusTwo = TField.Invert(two);

        constants[0][1][2] = one;
        constants[1][0][2] = minusOne;
        constants[2][0][0] = two;
        constants[2][1][1] = minusTwo;
        constants[0][2][0] = minusTwo;
        constants[1][2][1] = two;
        return constants;
    }

    /// <inheritdoc/>
    public static int MatrixSize => 2;

    /// <inheritdoc/>
    public static long[][] Basis => BasisMatrices;

    /// <inheritdoc/>
    public static long[][][] StructureConstants => Constants;
}

/// <summary>The Sp_2 matrix Lie group's sl_2 Lie algebra.</summary>
public readonly struct Sp2MatrixLieGroup<TField> : IMatrixLieGroup<TField>
    where TField : struct, IField<long>
{
    private static readonly long[][] BasisMatrices =
    [
        [0, 1, 0, 0],
        [0, 0, 1, 0],
        [1, 0, 0, TField.Invert(TField.One)],
    ];

    private static readonly long[][][] Constants = BuildSl2Constants();

    private static long[][][] BuildSl2Constants()
    {
        var constants = MatrixLieAlgebra<TField>.ZeroStructureConstants(3);
        var one = TField.One;
        var minusOne = TField.Invert(one);
        var two = TField.Combine(one, one);
        var minusTwo = TField.Invert(two);

        constants[0][1][2] = one;
        constants[1][0][2] = minusOne;
        constants[2][0][0] = two;
        constants[2][1][1] = minusTwo;
        constants[0][2][0] = minusTwo;
        constants[1][2][1] = two;
        return constants;
    }

    /// <inheritdoc/>
    public static int MatrixSize => 2;

    /// <inheritdoc/>
    public static long[][] Basis => BasisMatrices;

    /// <inheritdoc/>
    public static long[][][] StructureConstants => Constants;
}
