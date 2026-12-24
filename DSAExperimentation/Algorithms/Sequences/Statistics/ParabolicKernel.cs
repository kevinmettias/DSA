namespace DSAExperimentation.Algorithms.Sequences.Statistics;

/// <summary>Epanechnikov's parabola (1969): the shape with the least error, by a few hundredths, and 0 beyond the root of 5.</summary>
public readonly struct ParabolicKernel : IDensityKernel
{
    /// <inheritdoc/>
    public static double Density(double place) => Math.Max(0, 3 / (4 * Math.Sqrt(5)) * (1 - (place * place / 5)));
}
