namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The Bloch band dispersion of the one-dimensional tight-binding chain.</summary>
public static class BlochBand
{
    /// <summary>The chain dispersion E(k) = onsite − 2·t·cos(k).</summary>
    /// <param name="waveNumber">The wave number k in radians.</param>
    /// <param name="hopping">The hopping amplitude t.</param>
    /// <param name="onsite">The onsite energy.</param>
    /// <returns>The energy.</returns>
    public static double ChainEnergy(double waveNumber, double hopping, double onsite) =>
        onsite - (2.0 * hopping * Math.Cos(waveNumber));
}
