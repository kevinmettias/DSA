using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A weighted product of Pauli operators in a local Hamiltonian.</summary>
/// <param name="Coefficient">The real term coefficient.</param>
/// <param name="Operators">One Pauli operator per qubit.</param>
public sealed record PauliTerm(double Coefficient, PauliOperator[] Operators);

/// <summary>Exact finite local-Hamiltonian matrix construction and ground-energy evaluation.</summary>
public static class LocalHamiltonian
{
    /// <summary>Builds the matrix of a one- or two-qubit local Hamiltonian.</summary>
    /// <param name="qubitCount">The number of qubits, at most two.</param>
    /// <param name="terms">The Pauli terms.</param>
    /// <returns>The Hermitian matrix in computational basis order.</returns>
    public static Complex[][] BuildMatrix(int qubitCount, IReadOnlyList<PauliTerm> terms)
    {
        if (qubitCount < 1 || qubitCount > 2)
        {
            throw new ArgumentOutOfRangeException(nameof(qubitCount));
        }

        ArgumentNullException.ThrowIfNull(terms);
        var size = 1 << qubitCount;
        var matrix = new Complex[size][];
        for (var row = 0; row < size; row++)
        {
            matrix[row] = new Complex[size];
        }

        foreach (var term in terms)
        {
            if (term.Operators.Length != qubitCount)
            {
                throw new ArgumentException("Every Pauli term must act on all qubits.", nameof(terms));
            }

            for (var column = 0; column < size; column++)
            {
                var state = column;
                var phase = Complex.One;
                for (var qubit = 0; qubit < qubitCount; qubit++)
                {
                    var bit = (column >> qubit) & 1;
                    switch (term.Operators[qubit])
                    {
                        case PauliOperator.X:
                            state ^= 1 << qubit;
                            break;
                        case PauliOperator.Y:
                            state ^= 1 << qubit;
                            phase *= bit == 0 ? Complex.ImaginaryOne : -Complex.ImaginaryOne;
                            break;
                        case PauliOperator.Z:
                            if (bit == 1)
                            {
                                phase = -phase;
                            }

                            break;
                    }
                }

                matrix[state][column] += term.Coefficient * phase;
            }
        }

        return matrix;
    }

    /// <summary>Computes the exact minimum eigenvalue for a one- or two-qubit local Hamiltonian.</summary>
    /// <param name="qubitCount">The number of qubits, at most two.</param>
    /// <param name="terms">The Pauli terms.</param>
    /// <returns>The ground-state energy.</returns>
    public static double GroundEnergy(int qubitCount, IReadOnlyList<PauliTerm> terms)
    {
        var matrix = BuildMatrix(qubitCount, terms);
        var size = matrix.Length;
        if (size == 2)
        {
            var trace = (matrix[0][0] + matrix[1][1]).Real;
            var determinant = ((matrix[0][0] * matrix[1][1]) - (matrix[0][1] * matrix[1][0])).Real;
            var discriminant = Math.Max(0, (trace * trace) - (4 * determinant));
            return 0.5 * (trace - Math.Sqrt(discriminant));
        }

        // Faddeev-LeVerrier for the 4x4 Hermitian characteristic polynomial.
        var dimension = size;
        var coefficients = new double[dimension + 1];
        coefficients[dimension] = 1;
        var b = Identity(dimension);
        for (var k = 1; k <= dimension; k++)
        {
            var ab = Multiply(matrix, b);
            var ck = -Trace(ab) / k;
            coefficients[dimension - k] = ck.Real;
            for (var index = 0; index < dimension; index++)
            {
                ab[index][index] += ck;
            }

            b = ab;
        }

        var roots = PolynomialRoots.Of(coefficients);
        return roots.Min(root => root.Real);
    }

    private static Complex[][] Identity(int size)
    {
        var result = new Complex[size][];
        for (var row = 0; row < size; row++)
        {
            result[row] = new Complex[size];
            result[row][row] = Complex.One;
        }

        return result;
    }

    private static Complex[][] Multiply(Complex[][] left, Complex[][] right)
    {
        var size = left.Length;
        var result = new Complex[size][];
        for (var row = 0; row < size; row++)
        {
            result[row] = new Complex[size];
            for (var inner = 0; inner < size; inner++)
            {
                for (var column = 0; column < size; column++)
                {
                    result[row][column] += left[row][inner] * right[inner][column];
                }
            }
        }

        return result;
    }

    private static Complex Trace(Complex[][] matrix)
    {
        var trace = Complex.Zero;
        for (var index = 0; index < matrix.Length; index++)
        {
            trace += matrix[index][index];
        }

        return trace;
    }
}
