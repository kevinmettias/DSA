namespace DSAExperimentation.Algorithms.Sequences.Statistics;

/// <summary>The bell curve: no corners anywhere, and no end.</summary>
public readonly struct NormalKernel : IDensityKernel
{
    /// <inheritdoc/>
    public static double Density(double place) => Math.Exp(-place * place / 2) / Math.Sqrt(2 * Math.PI);
}
