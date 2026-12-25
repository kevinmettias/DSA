using System.Numerics;
using Complex = DSAExperimentation.Values.Numbers.ComplexNumbers.Complex;
using DSAExperimentation.Transformations.LinearMaps.Spectra;

namespace DSAExperimentation.Transformations.LinearMaps.Unitary;

/// <summary>A weighted product of Pauli operators in a local Hamiltonian.</summary>
/// <param name="Coefficient">The real term coefficient.</param>
/// <param name="Operators">One Pauli operator per qubit.</param>
public sealed record PauliTerm(double Coefficient, PauliOperator[] Operators);

// A sum of terms that each touch only a few qubits, though its matrix has a row for every one of the 2^n basis states. A product of
// Pauli operators sends each basis state to one other, with a factor of 1, -1, i or -i, so a term fills one entry in each column.
//
// Finding the least eigenvalue is as hard as anything a quantum computer can check (Kitaev), so no short way is to be had in general:
// this one works out the whole spectrum, in time 8^n.
/// <summary>Energies of a register of qubits given as a sum of products of Pauli operators.</summary>
public static class LocalHamiltonian
{
    private const int MostQubits = 10;

    /// <summary>Builds the matrix.</summary>
    /// <param name="qubitCount">The number of qubits, from 1 to 10.</param>
    /// <param name="terms">The terms, each with an operator for every qubit.</param>
    /// <returns>The Hermitian matrix, qubit q being bit q of a basis state's number.</returns>
    /// <exception cref="ArgumentException">A term does not have an operator for every qubit.</exception>
    public static Complex[][] BuildMatrix(int qubitCount, IReadOnlyList<PauliTerm> terms)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(qubitCount, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(qubitCount, MostQubits);
        ArgumentNullException.ThrowIfNull(terms);

        if (terms.Any(term => term.Operators.Length != qubitCount))
        {
            throw new ArgumentException("Every term must have an operator for every qubit.", nameof(terms));
        }

        var size = 1 << qubitCount;
        Complex[][] matrix = [.. Enumerable.Range(0, size).Select(_ => new Complex[size])];

        foreach (var term in terms)
        {
            var flips = Mask(term, PauliOperator.X) | Mask(term, PauliOperator.Y);
            var signs = Mask(term, PauliOperator.Z) | Mask(term, PauliOperator.Y);
            var turn = (BitOperations.PopCount((uint)Mask(term, PauliOperator.Y)) % 4) switch
            {
                0 => Complex.One,
                1 => Complex.ImaginaryOne,
                2 => -Complex.One,
                _ => -Complex.ImaginaryOne,
            };

            for (var state = 0; state < size; state++)
            {
                var isNegative = BitOperations.PopCount((uint)(state & signs)) % 2 == 1;
                matrix[state ^ flips][state] += (isNegative ? -term.Coefficient : term.Coefficient) * turn;
            }
        }

        return matrix;
    }

    /// <summary>Finds every energy.</summary>
    /// <param name="qubitCount">The number of qubits, from 1 to 10.</param>
    /// <param name="terms">The terms, each with an operator for every qubit.</param>
    /// <returns>The eigenvalues, the least first, each as often as it occurs.</returns>
    public static double[] Energies(int qubitCount, IReadOnlyList<PauliTerm> terms) => HermitianSpectrum.Of(BuildMatrix(qubitCount, terms));

    /// <summary>Finds the energy of the ground state.</summary>
    /// <param name="qubitCount">The number of qubits, from 1 to 10.</param>
    /// <param name="terms">The terms, each with an operator for every qubit.</param>
    /// <returns>The least eigenvalue.</returns>
    public static double GroundEnergy(int qubitCount, IReadOnlyList<PauliTerm> terms) => Energies(qubitCount, terms)[0];

    // The qubits that a term puts an operator on, as bits.
    private static int Mask(PauliTerm term, PauliOperator @operator) =>
        term.Operators.Select((given, qubit) => given == @operator ? 1 << qubit : 0).Sum();
}
