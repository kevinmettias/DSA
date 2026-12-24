namespace DSAExperimentation.Algorithms.Sequences.Statistics;

/// <summary>The shape into which each sample is spread: an even density around 0 with variance 1.</summary>
public interface IDensityKernel
{
    /// <summary>Reads the density.</summary>
    /// <param name="place">Where, in standard deviations.</param>
    /// <returns>The density.</returns>
    static abstract double Density(double place);
}
