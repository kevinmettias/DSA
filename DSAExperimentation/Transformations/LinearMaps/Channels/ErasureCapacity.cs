using DSAExperimentation.Operations.Measures.Entropy;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Transformations.LinearMaps.Channels;

/// <summary>Known finite quantum and classical capacities of the erasure channel.</summary>
public static class ErasureCapacity
{
    /// <summary>The quantum capacity 1 − 2p for an erasure channel with erasure probability p.</summary>
    /// <param name="erasureProbability">The erasure probability.</param>
    /// <returns>The quantum capacity in qubits per channel use.</returns>
    public static double QuantumCapacity(UnitInterval erasureProbability) =>
        Math.Max(0, CoherentInformation(erasureProbability));

    /// <summary>The classical capacity 1 − p of the same channel.</summary>
    /// <param name="erasureProbability">The erasure probability.</param>
    /// <returns>The classical capacity in bits per channel use.</returns>
    public static double ClassicalCapacity(UnitInterval erasureProbability) =>
        InformationMeasures.BinaryErasureCapacity(erasureProbability);

    /// <summary>The coherent information 1 − 2p of the erasure channel.</summary>
    /// <param name="erasureProbability">The erasure probability.</param>
    /// <returns>The coherent information in qubits per channel use.</returns>
    public static double CoherentInformation(UnitInterval erasureProbability) =>
        1.0 - (2.0 * erasureProbability);
}
