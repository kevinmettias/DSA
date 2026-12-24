using DSAExperimentation.Domain.Computing.Pseudorandom;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Parallel circuit complexity classes ordered by known containment.</summary>
public enum CircuitClass
{
    /// <summary>Constant-depth polynomial-size unbounded-fan-in circuits.</summary>
    Ac0 = 0,

    /// <summary>Logarithmic-depth bounded-fan-in circuits.</summary>
    Nc1 = 1,

    /// <summary>Polylogarithmic-depth bounded-fan-in circuits.</summary>
    Nc = 2,

    /// <summary>Polylogarithmic-depth unbounded-fan-in circuits, the same class as <see cref="Nc"/>.</summary>
    Ac = 3,

    /// <summary>Polynomial-size circuits, not necessarily uniform.</summary>
    PolynomialSize = 4,
}

/// <summary>Circuit complexity containment facts.</summary>
public static class CircuitComplexity
{
    /// <summary>Whether one circuit class is contained in another by the known hierarchy.</summary>
    /// <param name="smaller">The candidate subset class.</param>
    /// <param name="larger">The candidate superset class.</param>
    /// <returns>True when the inclusion is known.</returns>
    public static bool IsContainedIn(CircuitClass smaller, CircuitClass larger) =>
        Rank(smaller) <= Rank(larger);

    /// <summary>The standard circuit class embedding: AC0 ⊆ NC1 ⊆ NC = AC ⊆ P/poly.</summary>
    public const string Hierarchy = "AC0 ⊆ NC1 ⊆ NC = AC ⊆ P/poly.";

    // A gate over polynomially many wires is a tree of two-input gates of logarithmic depth, so one more
    // logarithmic factor of depth pays for unbounded fan-in and the two unions over all depths are equal.
    private static int Rank(CircuitClass value) =>
        (int)(value == CircuitClass.Ac ? CircuitClass.Nc : value);
}

/// <summary>Quantum complexity classes ordered by known containment.</summary>
public enum QuantumComplexityClass
{
    /// <summary>Deterministic polynomial time P.</summary>
    P = 0,

    /// <summary>Bounded-error probabilistic polynomial time BPP.</summary>
    Bpp = 1,

    /// <summary>Bounded-error quantum polynomial time BQP.</summary>
    Bqp = 2,

    /// <summary>Quantum classical Merlin-Arthur with a classical witness QCMA.</summary>
    Qcma = 3,

    /// <summary>Quantum Merlin-Arthur QMA with a quantum witness.</summary>
    Qma = 4,

    /// <summary>Probabilistic polynomial time PP.</summary>
    Pp = 5,

    /// <summary>Polynomial space PSPACE.</summary>
    Pspace = 6,
}

/// <summary>Quantum complexity containment facts.</summary>
public static class QuantumComplexity
{
    /// <summary>Whether one quantum complexity class is contained in another.</summary>
    /// <param name="smaller">The candidate subset class.</param>
    /// <param name="larger">The candidate superset class.</param>
    /// <returns>True when the inclusion holds.</returns>
    public static bool IsContainedIn(QuantumComplexityClass smaller, QuantumComplexityClass larger) =>
        (int)smaller <= (int)larger;

    /// <summary>The standard chain P ⊆ BPP ⊆ BQP ⊆ QCMA ⊆ QMA ⊆ PP ⊆ PSPACE.</summary>
    public const string Hierarchy = "P ⊆ BPP ⊆ BQP ⊆ QCMA ⊆ QMA ⊆ PP ⊆ PSPACE; QIP = PSPACE.";

    /// <summary>The QMA-complete local-Hamiltonian statement.</summary>
    public const string LocalHamiltonianComplete = "The 2-local Hamiltonian problem is QMA-complete.";
}

/// <summary>A finite QMA-style verifier evaluated by an observable expectation value.</summary>
public static class QmaVerifier
{
    /// <summary>Computes ⟨ψ|O|ψ⟩ for a normalized state and Hermitian observable.</summary>
    /// <param name="witness">The normalized witness state vector.</param>
    /// <param name="observable">The square observable matrix.</param>
    /// <returns>The real expectation value.</returns>
    public static double AcceptanceProbability(IReadOnlyList<Complex> witness, Complex[][] observable)
    {
        ArgumentNullException.ThrowIfNull(witness);
        ArgumentNullException.ThrowIfNull(observable);
        var size = witness.Count;
        if (size == 0 || observable.Length != size || observable.Any(row => row.Length != size))
        {
            throw new ArgumentException("Witness and observable dimensions must match.", nameof(observable));
        }

        var norm = 0.0;
        for (var index = 0; index < size; index++)
        {
            norm += witness[index].SquaredMagnitude;
        }

        if (Math.Abs(norm - 1.0) > 1e-8)
        {
            throw new ArgumentException("The QMA witness must be normalized.", nameof(witness));
        }

        var expectation = Complex.Zero;
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                expectation += Complex.Conjugate(witness[row]) * observable[row][column] * witness[column];
            }
        }

        return expectation.Real;
    }

    /// <summary>Accepts when the verifier expectation reaches the threshold.</summary>
    /// <param name="witness">The normalized witness state.</param>
    /// <param name="observable">The verifier observable.</param>
    /// <param name="threshold">The acceptance threshold, defaulting to 2/3.</param>
    /// <returns>True when the acceptance probability is at least the threshold.</returns>
    public static bool Accepts(
        IReadOnlyList<Complex> witness, Complex[][] observable, double threshold = 2.0 / 3.0) =>
        AcceptanceProbability(witness, observable) >= threshold - 1e-12;
}

/// <summary>Grover's query count and the quantum search complexity scale.</summary>
public static class QuantumQueryComplexity
{
    /// <summary>The optimal Grover iteration count floor(π/4 · √N).</summary>
    /// <param name="searchSpaceSize">The search-space size N.</param>
    /// <returns>The number of Grover iterations.</returns>
    public static int GroverIterations(int searchSpaceSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(searchSpaceSize);
        return (int)Math.Floor((Math.PI / 4.0) * Math.Sqrt(searchSpaceSize));
    }

    /// <summary>The deterministic classical query count for constant-vs-balanced Deutsch-Jozsa.</summary>
    /// <param name="inputBits">The domain bit width n, positive.</param>
    /// <returns>2^(n−1) + 1 worst-case queries.</returns>
    public static int DeterministicDeutschJozsaQueries(int inputBits)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(inputBits);
        return (1 << (inputBits - 1)) + 1;
    }

    /// <summary>The quantum query count for Deutsch-Jozsa: one query.</summary>
    public static int QuantumDeutschJozsaQueries => 1;

    /// <summary>The deterministic classical query count for unstructured search of N items.</summary>
    /// <param name="searchSpaceSize">The search-space size N.</param>
    /// <returns>N queries in the worst case.</returns>
    public static int ClassicalSearchQueries(int searchSpaceSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(searchSpaceSize);
        return searchSpaceSize;
    }
}

/// <summary>A finite deterministic-commitment interactive proof for graph 3-colouring.</summary>
public static class ColoringInteractiveProof
{
    private const int CommitmentModulus = 101;
    private const int ColorFactor = 37;
    private const int NonceFactor = 17;

    /// <summary>Runs the commitment-and-challenge protocol over a number of rounds.</summary>
    /// <param name="coloring">A candidate three-colouring, one colour per vertex.</param>
    /// <param name="edges">The graph edges.</param>
    /// <param name="rounds">The number of challenge rounds.</param>
    /// <param name="seed">The deterministic verifier/prover seed.</param>
    /// <returns>True when every challenge round accepts.</returns>
    public static bool Run(int[] coloring, IReadOnlyList<(int First, int Second)> edges, int rounds, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(coloring);
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        if (edges.Count == 0)
        {
            throw new ArgumentException("The graph needs at least one edge.", nameof(edges));
        }

        if (coloring.Any(color => color is < 0 or > 2))
        {
            throw new ArgumentException("Colours must be 0, 1 or 2.", nameof(coloring));
        }

        var mixer = new SplitMix64(seed);

        for (var round = 0; round < rounds; round++)
        {
            var permutation = PermutedColors(ref mixer);
            var nonces = new int[coloring.Length];
            var commitments = new int[coloring.Length];

            for (var vertex = 0; vertex < coloring.Length; vertex++)
            {
                nonces[vertex] = (int)(mixer.Next() % CommitmentModulus);
                commitments[vertex] = Commit(permutation[coloring[vertex]], nonces[vertex]);
            }

            var edge = edges[(int)(mixer.Next() % (ulong)edges.Count)];
            var firstColor = permutation[coloring[edge.First]];
            var secondColor = permutation[coloring[edge.Second]];

            if (Commit(firstColor, nonces[edge.First]) != commitments[edge.First]
                || Commit(secondColor, nonces[edge.Second]) != commitments[edge.Second]
                || firstColor == secondColor)
            {
                return false;
            }
        }

        return true;
    }

    private static int[] PermutedColors(ref SplitMix64 mixer)
    {
        var permutation = new[] { 0, 1, 2 };
        for (var index = permutation.Length - 1; index > 0; index--)
        {
            var swap = (int)(mixer.Next() % (ulong)(index + 1));
            (permutation[index], permutation[swap]) = (permutation[swap], permutation[index]);
        }

        return permutation;
    }

    private static int Commit(int color, int nonce) =>
        ((color * ColorFactor) + (nonce * NonceFactor) + 11) % CommitmentModulus;
}
