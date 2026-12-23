using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;
using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Domain.Science.Ecology;

/// <summary>Finite biodiversity indices and species-area witnesses.</summary>
public static class BiodiversityModels
{
    /// <summary>Shannon diversity index −Σ p ln p.</summary>
    /// <param name="counts">The positive species counts.</param>
    /// <returns>The Shannon index.</returns>
    public static double Shannon(IReadOnlyList<int> counts)
    {
        // Ecology reads the index in nats, ShannonEntropy in bits.
        return ShannonEntropy.Of(Proportions(counts)) * Math.Log(2);
    }

    /// <summary>Gini-Simpson diversity 1 − Σ p².</summary>
    /// <param name="counts">The positive species counts.</param>
    /// <returns>The Gini-Simpson index.</returns>
    public static double GiniSimpson(IReadOnlyList<int> counts)
    {
        var proportions = Proportions(counts);
        return 1 - EuclideanInnerProduct.InnerProduct(proportions, proportions);
    }

    /// <summary>The power-law species-area relation S = c A^z.</summary>
    /// <param name="c">The positive intercept constant.</param>
    /// <param name="area">The positive area.</param>
    /// <param name="z">The positive exponent.</param>
    /// <returns>The expected species richness.</returns>
    public static double SpeciesArea(double c, double area, double z)
    {
        if (c <= 0 || area <= 0 || z <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(area));
        }

        return c * Math.Pow(area, z);
    }

    // Each species' share of the individuals counted.
    private static double[] Proportions(IReadOnlyList<int> counts)
    {
        ValidateCounts(counts);
        double total = counts.Sum();
        return [.. counts.Select(count => count / total)];
    }

    private static void ValidateCounts(IReadOnlyList<int> counts)
    {
        ArgumentNullException.ThrowIfNull(counts);
        if (counts.Count == 0 || counts.Any(count => count <= 0))
        {
            throw new ArgumentException("Species counts must be nonempty and positive.", nameof(counts));
        }
    }
}
