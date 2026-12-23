using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The complex number field as a scalar witness for qubit vector spaces.</summary>
public readonly struct ComplexField : DSAExperimentation.Domain.Mathematics.Algebra.Rings.IField<Complex>
{
    /// <inheritdoc/>
    public static Complex Identity => Complex.Zero;

    /// <inheritdoc/>
    public static Complex One => Complex.One;

    /// <inheritdoc/>
    public static Complex Combine(Complex left, Complex right) => left + right;

    /// <inheritdoc/>
    public static Complex Invert(Complex value) => -value;

    /// <inheritdoc/>
    public static Complex Multiply(Complex left, Complex right) => left * right;

    /// <inheritdoc/>
    public static Complex MultiplicativeInverse(Complex value)
    {
        if (value == Complex.Zero)
        {
            throw new DivideByZeroException("Zero has no multiplicative inverse.");
        }

        return Complex.Reciprocal(value);
    }
}

/// <summary>A two-component complex qubit vector.</summary>
/// <param name="First">The first amplitude.</param>
/// <param name="Second">The second amplitude.</param>
public readonly record struct ComplexVector(Complex First, Complex Second);

/// <summary>The two-dimensional complex Hilbert vector space C².</summary>
public readonly struct QubitVectorSpace : IVectorSpace<ComplexVector, Complex>
{
    /// <inheritdoc/>
    public static ComplexVector Identity => new(Complex.Zero, Complex.Zero);

    /// <inheritdoc/>
    public static ComplexVector Combine(ComplexVector left, ComplexVector right) =>
        new(left.First + right.First, left.Second + right.Second);

    /// <inheritdoc/>
    public static ComplexVector Invert(ComplexVector value) => new(-value.First, -value.Second);

    /// <inheritdoc/>
    public static ComplexVector Scale(ComplexVector value, Complex scalar) =>
        new(value.First * scalar, value.Second * scalar);
}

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
}

/// <summary>Finite quantum witnesses: Pauli matrices, qubit states and the Born rule.</summary>
public static class QuantumMechanics
{
    /// <summary>The Pauli X matrix.</summary>
    public static ComplexMatrix2 PauliX => new(Complex.Zero, Complex.One, Complex.One, Complex.Zero);

    /// <summary>The Pauli Y matrix.</summary>
    public static ComplexMatrix2 PauliY => new(Complex.Zero, -Complex.ImaginaryOne, Complex.ImaginaryOne, Complex.Zero);

    /// <summary>The Pauli Z matrix.</summary>
    public static ComplexMatrix2 PauliZ => new(Complex.One, Complex.Zero, Complex.Zero, -Complex.One);

    /// <summary>The Hadamard gate.</summary>
    public static ComplexMatrix2 Hadamard
    {
        get
        {
            var scale = 1.0 / Math.Sqrt(2.0);
            return new ComplexMatrix2(scale, scale, scale, -scale);
        }
    }

    /// <summary>The standard Hermitian inner product on C², conjugate-linear in the first argument.</summary>
    /// <param name="left">The bra vector.</param>
    /// <param name="right">The ket vector.</param>
    /// <returns>⟨left, right⟩.</returns>
    public static Complex InnerProduct(ComplexVector left, ComplexVector right) =>
        (Complex.Conjugate(left.First) * right.First) + (Complex.Conjugate(left.Second) * right.Second);

    /// <summary>The squared norm of a qubit vector.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>⟨vector, vector⟩.</returns>
    public static double NormSquared(ComplexVector vector) => InnerProduct(vector, vector).Real;

    /// <summary>The Born probability |⟨outcome, state⟩|² for normalized state and outcome.</summary>
    /// <param name="state">The normalized state vector.</param>
    /// <param name="outcome">The normalized outcome vector.</param>
    /// <returns>The probability.</returns>
    public static double BornProbability(ComplexVector state, ComplexVector outcome)
    {
        var amplitude = InnerProduct(outcome, state);
        return amplitude.Magnitude * amplitude.Magnitude;
    }

    /// <summary>The computational-basis qubit |0⟩.</summary>
    public static ComplexVector ZeroState => new(Complex.One, Complex.Zero);

    /// <summary>The computational-basis qubit |1⟩.</summary>
    public static ComplexVector OneState => new(Complex.Zero, Complex.One);

    /// <summary>The equal superposition |+⟩ = (|0⟩+|1⟩)/√2.</summary>
    public static ComplexVector PlusState => new(1.0 / Math.Sqrt(2.0), 1.0 / Math.Sqrt(2.0));

    /// <summary>The tensor product of two qubit vectors as a four-component vector.</summary>
    /// <param name="left">The first vector.</param>
    /// <param name="right">The second vector.</param>
    /// <returns>The product amplitudes [00,01,10,11].</returns>
    public static Complex[] TensorProduct(ComplexVector left, ComplexVector right) =>
        [left.First * right.First, left.First * right.Second, left.Second * right.First, left.Second * right.Second];
}
