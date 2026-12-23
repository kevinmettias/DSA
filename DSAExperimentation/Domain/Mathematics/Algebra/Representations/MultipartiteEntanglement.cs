using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite three-qubit entanglement measures for GHZ and W states.</summary>
public static class MultipartiteEntanglement
{
    /// <summary>The W state (|001⟩+|010⟩+|100⟩)/√3 in qubit-0-least-significant indexing.</summary>
    /// <returns>The eight-component state vector.</returns>
    public static Complex[] WState()
    {
        var amplitude = 1.0 / Math.Sqrt(3.0);
        return
        [
            Complex.Zero, new(amplitude, 0), new(amplitude, 0), Complex.Zero,
            new(amplitude, 0), Complex.Zero, Complex.Zero, Complex.Zero,
        ];
    }

    /// <summary>Traces out qubits 1 and 2, returning the two-by-two reduced density matrix of qubit 0.</summary>
    /// <param name="state">The eight-component three-qubit pure state.</param>
    /// <returns>The reduced density matrix.</returns>
    public static Complex[][] ReducedQubitZero(IReadOnlyList<Complex> state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Count != 8)
        {
            throw new ArgumentException("The state must be a three-qubit state vector.", nameof(state));
        }

        var reduced = new Complex[2][]
        {
            [Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.Zero],
        };
        for (var rest = 0; rest < 4; rest++)
        {
            for (var first = 0; first < 2; first++)
            {
                for (var second = 0; second < 2; second++)
                {
                    var left = state[(rest << 1) | first];
                    var right = state[(rest << 1) | second];
                    reduced[first][second] += left * Complex.Conjugate(right);
                }
            }
        }

        return reduced;
    }

    /// <summary>The entanglement entropy of qubit 0 against the other two qubits.</summary>
    /// <param name="state">The three-qubit pure state.</param>
    /// <returns>The von Neumann entropy in bits.</returns>
    public static double QubitEntanglementEntropy(Complex[] state) =>
        DensityMatrixOperations.VonNeumannEntropy(ReducedQubitZero(state));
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
