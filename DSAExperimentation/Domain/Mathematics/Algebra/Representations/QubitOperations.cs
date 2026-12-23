using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite quantum witnesses: Pauli matrices, qubit states and the Born rule.</summary>
public static class QubitOperations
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
