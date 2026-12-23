namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Known finite quantum and classical capacities of the erasure channel.</summary>
public static class ErasureCapacity
{
    /// <summary>The quantum capacity 1 − 2p for an erasure channel with erasure probability p.</summary>
    /// <param name="erasureProbability">The erasure probability in [0, 1].</param>
    /// <returns>The quantum capacity in qubits per channel use.</returns>
    public static double QuantumCapacity(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return Math.Max(0, 1.0 - (2.0 * erasureProbability));
    }

    /// <summary>The classical capacity 1 − p of the same channel.</summary>
    /// <param name="erasureProbability">The erasure probability in [0, 1].</param>
    /// <returns>The classical capacity in bits per channel use.</returns>
    public static double ClassicalCapacity(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return 1.0 - erasureProbability;
    }

    /// <summary>The coherent information 1 − 2p of the erasure channel.</summary>
    /// <param name="erasureProbability">The erasure probability in [0, 1].</param>
    /// <returns>The coherent information in qubits per channel use.</returns>
    public static double CoherentInformation(double erasureProbability)
    {
        if (double.IsNaN(erasureProbability) || erasureProbability < 0 || erasureProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(erasureProbability));
        }

        return 1.0 - (2.0 * erasureProbability);
    }
}
