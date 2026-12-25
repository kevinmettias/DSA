using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Transformations.LinearMaps.Elimination;

namespace DSAExperimentation.Transformations.LinearMaps.Groups;

// The classical groups at every size and over every field: all invertible matrices, those of determinant 1, and those
// that keep a symmetric, a Hermitian or an alternating form. The unitary ones have complex entries a + bi, written as the
// real blocks ((a, −b), (b, a)), so that they too are matrices over the field.
/// <summary>GL(n): the invertible matrices.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TSize">The size n.</typeparam>
public readonly struct GeneralLinearGroup<TElement, TField, TSize> : IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
    where TSize : struct, IMatrixSize
{
    /// <inheritdoc/>
    public static int MatrixSize => TSize.Size;

    /// <inheritdoc/>
    public static TElement[][] Basis { get; } =
        [.. Pairs().Select(at => ClassicalMatrices<TElement, TField>.With(TSize.Size, (at.Row, at.Column, TField.One)))];

    /// <inheritdoc/>
    public static bool Contains(TElement[] matrix) =>
        !EqualityComparer<TElement>.Default.Equals(RingDeterminant<TElement, TField>.Of(matrix, TSize.Size), TField.Identity);

    private static IEnumerable<(int Row, int Column)> Pairs() =>
        from row in Enumerable.Range(0, TSize.Size) from column in Enumerable.Range(0, TSize.Size) select (row, column);
}

/// <summary>SL(n): the matrices of determinant 1. Its algebra is that of the matrices with trace 0.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TSize">The size n.</typeparam>
public readonly struct SpecialLinearGroup<TElement, TField, TSize> : IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
    where TSize : struct, IMatrixSize
{
    /// <inheritdoc/>
    public static int MatrixSize => TSize.Size;

    /// <inheritdoc/>
    public static TElement[][] Basis { get; } =
    [
        .. from row in Enumerable.Range(0, TSize.Size)
           from column in Enumerable.Range(0, TSize.Size)
           where row != column
           select ClassicalMatrices<TElement, TField>.With(TSize.Size, (row, column, TField.One)),
        .. Enumerable.Range(1, TSize.Size - 1).Select(row => ClassicalMatrices<TElement, TField>.With(
            TSize.Size, (row - 1, row - 1, TField.One), (row, row, TField.Invert(TField.One)))),
    ];

    /// <inheritdoc/>
    public static bool Contains(TElement[] matrix) =>
        EqualityComparer<TElement>.Default.Equals(RingDeterminant<TElement, TField>.Of(matrix, TSize.Size), TField.One);
}

/// <summary>SO(n): the rotations, matrices of determinant 1 whose transpose is their inverse. Its algebra is that of the antisymmetric matrices.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field, in which 2 is not 0.</typeparam>
/// <typeparam name="TSize">The size n.</typeparam>
public readonly struct SpecialOrthogonalGroup<TElement, TField, TSize> : IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
    where TSize : struct, IMatrixSize
{
    /// <inheritdoc/>
    public static int MatrixSize => TSize.Size;

    /// <inheritdoc/>
    public static TElement[][] Basis { get; } =
    [
        .. from row in Enumerable.Range(0, TSize.Size)
           from column in Enumerable.Range(0, row)
           select ClassicalMatrices<TElement, TField>.With(
               TSize.Size, (row, column, TField.One), (column, row, TField.Invert(TField.One))),
    ];

    /// <inheritdoc/>
    public static bool Contains(TElement[] matrix) =>
        ClassicalMatrices<TElement, TField>.Keeps(matrix, MatrixLieAlgebra<TElement, TField>.Identity(TSize.Size), TSize.Size)
        && EqualityComparer<TElement>.Default.Equals(RingDeterminant<TElement, TField>.Of(matrix, TSize.Size), TField.One);
}

/// <summary>SU(n): the complex matrices of determinant 1 whose conjugate transpose is their inverse, as real matrices of twice the size.</summary>
/// <typeparam name="TElement">The real and imaginary parts of the entries.</typeparam>
/// <typeparam name="TField">Their field, in which 2 is not 0.</typeparam>
/// <typeparam name="TSize">The size n.</typeparam>
public readonly struct SpecialUnitaryGroup<TElement, TField, TSize> : IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
    where TSize : struct, IMatrixSize
{
    /// <inheritdoc/>
    public static int MatrixSize => 2 * TSize.Size;

    // The matrices a + bi with a antisymmetric, and b symmetric with trace 0.
    /// <inheritdoc/>
    public static TElement[][] Basis { get; } =
    [
        .. from row in Enumerable.Range(0, TSize.Size)
           from column in Enumerable.Range(0, row)
           from isReal in new[] { true, false }
           select Blocks((row, column, TField.One, isReal), (column, row, isReal ? TField.Invert(TField.One) : TField.One, isReal)),
        .. Enumerable.Range(1, TSize.Size - 1).Select(row =>
            Blocks((row - 1, row - 1, TField.One, false), (row, row, TField.Invert(TField.One), false))),
    ];

    /// <inheritdoc/>
    public static bool Contains(TElement[] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var size = TSize.Size;
        (TElement Real, TElement Imaginary)[] entries =
        [
            .. from row in Enumerable.Range(0, size)
               from column in Enumerable.Range(0, size)
               select (matrix[(row * 2 * size) + column], matrix[((row + size) * 2 * size) + column]),
        ];

        return matrix.SequenceEqual(Blocks([.. entries.SelectMany((entry, index) => new[]
            {
                (index / size, index % size, entry.Real, true), (index / size, index % size, entry.Imaginary, false),
            })]))
            && ClassicalMatrices<TElement, TField>.Keeps(matrix, MatrixLieAlgebra<TElement, TField>.Identity(2 * size), 2 * size)
            && RingDeterminant<(TElement, TElement), GaussianExtension<TElement, TField>>.Of(entries, size)
                .Equals(GaussianExtension<TElement, TField>.One);
    }

    private static TElement[] Blocks(params (int Row, int Column, TElement Value, bool IsReal)[] entries) =>
        ClassicalMatrices<TElement, TField>.With(2 * TSize.Size, [.. entries.SelectMany(entry => entry.IsReal
            ? new[] { (entry.Row, entry.Column, entry.Value), (entry.Row + TSize.Size, entry.Column + TSize.Size, entry.Value) }
            : [(entry.Row + TSize.Size, entry.Column, entry.Value), (entry.Row, entry.Column + TSize.Size, TField.Invert(entry.Value))])]);
}

/// <summary>Sp(2n): the matrices that keep the alternating form J = ((0, I), (−I, 0)).</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
/// <typeparam name="TSize">The size n of each block.</typeparam>
public readonly struct SymplecticGroup<TElement, TField, TSize> : IMatrixLieGroup<TElement, TField>
    where TField : struct, IField<TElement>
    where TSize : struct, IMatrixSize
{
    private static readonly TElement[] Form = ClassicalMatrices<TElement, TField>.With(
        2 * TSize.Size, [.. Enumerable.Range(0, TSize.Size).SelectMany(row => new[]
        {
            (row, row + TSize.Size, TField.One), (row + TSize.Size, row, TField.Invert(TField.One)),
        })]);

    /// <inheritdoc/>
    public static int MatrixSize => 2 * TSize.Size;

    // The blocks ((a, b), (c, −aᵀ)) with b and c symmetric.
    /// <inheritdoc/>
    public static TElement[][] Basis { get; } =
    [
        .. from row in Enumerable.Range(0, TSize.Size)
           from column in Enumerable.Range(0, TSize.Size)
           select ClassicalMatrices<TElement, TField>.With(
               2 * TSize.Size, (row, column, TField.One), (column + TSize.Size, row + TSize.Size, TField.Invert(TField.One))),
        .. from row in Enumerable.Range(0, TSize.Size)
           from column in Enumerable.Range(0, row + 1)
           from isUpper in new[] { true, false }
           select ClassicalMatrices<TElement, TField>.With(2 * TSize.Size, [.. new[] { (row, column), (column, row) }.Distinct()
               .Select(at => isUpper ? (at.Item1, at.Item2 + TSize.Size, TField.One) : (at.Item1 + TSize.Size, at.Item2, TField.One))]),
    ];

    /// <inheritdoc/>
    public static bool Contains(TElement[] matrix) => ClassicalMatrices<TElement, TField>.Keeps(matrix, Form, 2 * TSize.Size);
}

/// <summary>The two steps the classical groups share.</summary>
/// <typeparam name="TElement">The entries.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
internal static class ClassicalMatrices<TElement, TField>
    where TField : struct, IField<TElement>
{
    /// <summary>The matrix with some entries, and 0 elsewhere.</summary>
    /// <param name="size">The number of rows.</param>
    /// <param name="entries">The entries.</param>
    /// <returns>The matrix, row after row.</returns>
    public static TElement[] With(int size, params (int Row, int Column, TElement Value)[] entries)
    {
        var matrix = Enumerable.Repeat(TField.Identity, size * size).ToArray();

        foreach (var (row, column, value) in entries)
        {
            matrix[(row * size) + column] = value;
        }

        return matrix;
    }

    /// <summary>Whether MᵀFM = F.</summary>
    /// <param name="matrix">M.</param>
    /// <param name="form">F.</param>
    /// <param name="size">The number of rows of both.</param>
    /// <returns>True when M keeps the form F.</returns>
    public static bool Keeps(TElement[] matrix, TElement[] form, int size) =>
        MatrixLieAlgebra<TElement, TField>.Multiply(
            MatrixLieAlgebra<TElement, TField>.Transpose(matrix, size),
            MatrixLieAlgebra<TElement, TField>.Multiply(form, matrix, size),
            size).SequenceEqual(form);
}
