using System.Numerics;
using Complex = DSAExperimentation.Domain.Mathematics.Algebra.Rings.Complex;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>How much some qubits of a register in a pure state know about the others.</summary>
public static class MultipartiteEntanglement
{
    /// <summary>The state in which exactly one of n qubits is 1, each with the same amplitude 1/√n.</summary>
    /// <param name="qubitCount">The number of qubits, from 1 to 20.</param>
    /// <returns>The state vector, qubit q being bit q of a basis state's number.</returns>
    public static Complex[] WState(int qubitCount = 3)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(qubitCount, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(qubitCount, 20);

        return [.. Enumerable.Range(0, 1 << qubitCount)
            .Select(basis => BitOperations.PopCount((uint)basis) == 1 ? new Complex(1 / Math.Sqrt(qubitCount), 0) : Complex.Zero)];
    }

    /// <summary>
    /// The entropy of some qubits of a register in a pure state. It is 0 when they have nothing to do with the others, and the others
    /// always have the same entropy.
    /// </summary>
    /// <param name="state">The state vector, qubit q being bit q of a basis state's number.</param>
    /// <param name="qubits">The qubits, each once.</param>
    /// <returns>The von Neumann entropy in bits, at most the number of qubits given and at most the number of the others.</returns>
    /// <exception cref="ArgumentException">The state's length is no power of two, or a qubit is not there or given twice.</exception>
    public static double EntanglementEntropy(IReadOnlyList<Complex> state, params int[] qubits)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(qubits);

        if (!BitOperations.IsPow2(state.Count))
        {
            throw new ArgumentException("The state must be one of a register of qubits.", nameof(state));
        }

        // A density matrix counts its parts from the one whose index changes slowest, which is the last qubit.
        var count = BitOperations.Log2((uint)state.Count);
        int[] sizes = [.. Enumerable.Repeat(2, count)];
        int[] kept = [.. qubits.Select(qubit => count - 1 - qubit).Order()];

        return DensityMatrixOperations.VonNeumannEntropy(DensityMatrix.PartialTrace(DensityMatrix.FromPure(state), sizes, kept));
    }
}

/// <summary>Finite BB84 key sifting and error-rate witnesses.</summary>
public static class Bb84Qkd
{
    /// <summary>Extracts the sifted key where Alice and Bob chose the same basis.</summary>
    /// <param name="aliceBits">Alice's random bits (0/1).</param>
    /// <param name="aliceBases">Alice's bases (0 = computational, 1 = Hadamard).</param>
    /// <param name="bobBases">Bob's bases.</param>
    /// <returns>The sifted key bits and matching positions.</returns>
    public static (int[] Key, int[] Positions) Sift(
        IReadOnlyList<int> aliceBits, IReadOnlyList<int> aliceBases, IReadOnlyList<int> bobBases)
    {
        ArgumentNullException.ThrowIfNull(aliceBits);
        ArgumentNullException.ThrowIfNull(aliceBases);
        ArgumentNullException.ThrowIfNull(bobBases);
        if (aliceBits.Count != aliceBases.Count || aliceBits.Count != bobBases.Count)
        {
            throw new ArgumentException("Alice's bits, Alice's bases and Bob's bases must have equal length.");
        }

        if (aliceBits.Any(bit => bit is not (0 or 1))
            || aliceBases.Any(basis => basis is not (0 or 1))
            || bobBases.Any(basis => basis is not (0 or 1)))
        {
            throw new ArgumentException("Bits and bases must be 0 or 1.");
        }

        var key = new List<int>();
        var positions = new List<int>();
        for (var index = 0; index < aliceBits.Count; index++)
        {
            if (aliceBases[index] == bobBases[index])
            {
                key.Add(aliceBits[index]);
                positions.Add(index);
            }
        }

        return ([.. key], [.. positions]);
    }

    /// <summary>The measured bit-error rate between two equal-length sifted keys.</summary>
    /// <param name="aliceKey">Alice's sifted bits.</param>
    /// <param name="bobKey">Bob's sifted bits.</param>
    /// <returns>The fraction of mismatching positions.</returns>
    public static double ErrorRate(IReadOnlyList<int> aliceKey, IReadOnlyList<int> bobKey)
    {
        ArgumentNullException.ThrowIfNull(aliceKey);
        ArgumentNullException.ThrowIfNull(bobKey);
        if (aliceKey.Count == 0 || aliceKey.Count != bobKey.Count)
        {
            throw new ArgumentException("Keys must be nonempty and equally sized.");
        }

        var errors = 0;
        for (var index = 0; index < aliceKey.Count; index++)
        {
            if (aliceKey[index] != bobKey[index])
            {
                errors++;
            }
        }

        return errors / (double)aliceKey.Count;
    }
}
