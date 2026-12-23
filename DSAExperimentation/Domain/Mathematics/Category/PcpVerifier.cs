using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Finite probabilistically-checkable local verifier for graph 3-colouring.</summary>
public static class PcpVerifier
{
    /// <summary>Runs a local edge-query verifier against a candidate coloring proof.</summary>
    /// <param name="proof">The coloring witnesses indexed by vertex.</param>
    /// <param name="edges">The graph edges.</param>
    /// <param name="rounds">The number of random edge queries, positive.</param>
    /// <param name="seed">The deterministic generator seed.</param>
    /// <returns>True when every sampled edge has differently coloured endpoints.</returns>
    public static bool VerifyColoring(
        IReadOnlyList<int> proof,
        IReadOnlyList<(int First, int Second)> edges,
        int rounds,
        ulong seed = 1)
    {
        Validate(proof, edges);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        var generator = new SplitMix64(seed);
        for (var round = 0; round < rounds; round++)
        {
            var edge = edges[(int)(generator.Next() % (ulong)edges.Count)];
            if (proof[edge.First] == proof[edge.Second])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The fraction of edges accepted by the local verifier.</summary>
    /// <param name="proof">The coloring witness.</param>
    /// <param name="edges">The graph edges.</param>
    /// <returns>The acceptance fraction in [0, 1].</returns>
    public static double AcceptanceProbability(
        IReadOnlyList<int> proof, IReadOnlyList<(int First, int Second)> edges)
    {
        Validate(proof, edges);
        var accepted = edges.Count(edge => proof[edge.First] != proof[edge.Second]);
        return accepted / (double)edges.Count;
    }

    private static void Validate(IReadOnlyList<int> proof, IReadOnlyList<(int First, int Second)> edges)
    {
        ArgumentNullException.ThrowIfNull(proof);
        ArgumentNullException.ThrowIfNull(edges);
        if (proof.Count == 0 || edges.Count == 0)
        {
            throw new ArgumentException("Proof and edge list must be nonempty.");
        }

        if (edges.Any(edge =>
            edge.First < 0 || edge.First >= proof.Count || edge.Second < 0 || edge.Second >= proof.Count))
        {
            throw new ArgumentOutOfRangeException(nameof(edges));
        }
    }
}
