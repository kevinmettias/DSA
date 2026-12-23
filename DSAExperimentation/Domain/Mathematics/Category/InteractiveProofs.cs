using DSAExperimentation.Domain.Computing.Pseudorandom;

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

    /// <summary>Polylogarithmic-depth unbounded-fan-in circuits.</summary>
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
        (int)smaller <= (int)larger;

    /// <summary>The standard circuit class embedding: AC0 ⊆ NC1 ⊆ NC ⊆ AC ⊆ P/poly.</summary>
    public const string Hierarchy = "AC0 ⊆ NC1 ⊆ NC ⊆ AC ⊆ P/poly.";
}

/// <summary>Quantum complexity classes ordered by known containment.</summary>
public enum QuantumComplexityClass
{
    /// <summary>Bounded-error probabilistic polynomial time.</summary>
    Bpp = 0,

    /// <summary>Bounded-error quantum polynomial time.</summary>
    Bqp = 1,

    /// <summary>Quantum Merlin-Arthur.</summary>
    Qma = 2,

    /// <summary>Polynomial space.</summary>
    Pspace = 3,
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

    /// <summary>The standard chain BPP ⊆ BQP ⊆ QMA ⊆ PSPACE.</summary>
    public const string Hierarchy = "BPP ⊆ BQP ⊆ QMA ⊆ PSPACE.";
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
