using System.Numerics;
using DSAExperimentation.Algorithms.Matrices.Spectra;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A weighted product of Pauli operators in a local Hamiltonian.</summary>
/// <param name="Coefficient">The real term coefficient.</param>
/// <param name="Operators">One Pauli operator per qubit.</param>
public sealed record PauliTerm(double Coefficient, PauliOperator[] Operators);

/// <summary>Finite local-Hamiltonian matrix construction and ground-energy evaluation.</summary>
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

    /// <summary>Computes the minimum eigenvalue of a one- or two-qubit local Hamiltonian.</summary>
    /// <param name="qubitCount">The number of qubits, at most two.</param>
    /// <param name="terms">The Pauli terms.</param>
    /// <returns>The ground-state energy.</returns>
    public static double GroundEnergy(int qubitCount, IReadOnlyList<PauliTerm> terms)
    {
        // A + iB is Hermitian exactly when [[A, -B], [B, A]] is symmetric, and the second matrix has the
        // eigenvalues of the first, each twice.
        var matrix = BuildMatrix(qubitCount, terms);
        double[][] real =
        [
            .. matrix.Select(row => row.Select(entry => entry.Real).Concat(row.Select(entry => -entry.Imaginary)).ToArray()),
            .. matrix.Select(row => row.Select(entry => entry.Imaginary).Concat(row.Select(entry => entry.Real)).ToArray()),
        ];
        return SymmetricEigenbasis.Of(real).Values[0];
    }
}
