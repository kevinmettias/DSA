namespace DSAExperimentation.Domain.Science.Ecology;

/// <summary>Finite biodiversity indices and species-area witnesses.</summary>
public static class BiodiversityModels
{
    /// <summary>Shannon diversity index −Σ p ln p.</summary>
    /// <param name="counts">The positive species counts.</param>
    /// <returns>The Shannon index.</returns>
    public static double Shannon(IReadOnlyList<int> counts)
    {
        ValidateCounts(counts);
        double total = counts.Sum();
        var index = 0.0;
        foreach (var count in counts)
        {
            var probability = count / total;
            index -= probability * Math.Log(probability);
        }

        return index;
    }

    /// <summary>Gini-Simpson diversity 1 − Σ p².</summary>
    /// <param name="counts">The positive species counts.</param>
    /// <returns>The Gini-Simpson index.</returns>
    public static double GiniSimpson(IReadOnlyList<int> counts)
    {
        ValidateCounts(counts);
        double total = counts.Sum();
        var sum = 0.0;
        foreach (var count in counts)
        {
            var probability = count / total;
            sum += probability * probability;
        }

        return 1 - sum;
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

    private static void ValidateCounts(IReadOnlyList<int> counts)
    {
        ArgumentNullException.ThrowIfNull(counts);
        if (counts.Count == 0 || counts.Any(count => count <= 0))
        {
            throw new ArgumentException("Species counts must be nonempty and positive.", nameof(counts));
        }
    }
}
