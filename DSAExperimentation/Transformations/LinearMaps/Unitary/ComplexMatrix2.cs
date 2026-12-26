using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Transformations.LinearMaps.Unitary;

/// <summary>A two-by-two complex matrix, flattened as a record.</summary>
/// <param name="A">Top-left entry.</param>
/// <param name="B">Top-right entry.</param>
/// <param name="C">Bottom-left entry.</param>
/// <param name="D">Bottom-right entry.</param>
public readonly record struct ComplexMatrix2(Complex A, Complex B, Complex C, Complex D)
{
    /// <summary>The identity matrix.</summary>
    public static ComplexMatrix2 Identity => new(Complex.One, Complex.Zero, Complex.Zero, Complex.One);

    /// <summary>The zero matrix.</summary>
    public static ComplexMatrix2 Zero => default;

    /// <summary>Matrix multiplication.</summary>
    /// <param name="left">The left factor.</param>
    /// <param name="right">The right factor.</param>
    /// <returns>Their product.</returns>
    public static ComplexMatrix2 operator *(ComplexMatrix2 left, ComplexMatrix2 right) =>
        new(
            (left.A * right.A) + (left.B * right.C),
            (left.A * right.B) + (left.B * right.D),
            (left.C * right.A) + (left.D * right.C),
            (left.C * right.B) + (left.D * right.D));

    /// <summary>Matrix addition.</summary>
    /// <param name="left">The left matrix.</param>
    /// <param name="right">The right matrix.</param>
    /// <returns>Their sum.</returns>
    public static ComplexMatrix2 operator +(ComplexMatrix2 left, ComplexMatrix2 right) =>
        new(left.A + right.A, left.B + right.B, left.C + right.C, left.D + right.D);

    /// <summary>Subtracts one matrix from another entry by entry.</summary>
    /// <param name="left">The matrix to subtract from.</param>
    /// <param name="right">The matrix to subtract.</param>
    public static ComplexMatrix2 operator -(ComplexMatrix2 left, ComplexMatrix2 right) =>
        new(left.A - right.A, left.B - right.B, left.C - right.C, left.D - right.D);

    /// <summary>Multiplies every entry by one real number.</summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="scalar">The number.</param>
    public static ComplexMatrix2 operator *(ComplexMatrix2 matrix, double scalar) =>
        new(matrix.A * scalar, matrix.B * scalar, matrix.C * scalar, matrix.D * scalar);
}
