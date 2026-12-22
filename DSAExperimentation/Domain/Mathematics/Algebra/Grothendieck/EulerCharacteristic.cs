using DSAExperimentation.Domain.Mathematics.Algebra.Homology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Grothendieck;

// The finite chain complex's Euler characteristic, the alternating sum of its chain ranks, as the
// K_0/Grothendieck-group witness: a finite complex of free modules has class sum_n (-1)^n rank(C_n).
/// <summary>The alternating rank sum of a finite chain complex, its K_0 Euler characteristic.</summary>
public static class EulerCharacteristic
{
    /// <summary>Computes the alternating sum of chain-module ranks.</summary>
    /// <typeparam name="TModule">The chain complex's module type parameter.</typeparam>
    /// <param name="complex">The finite chain complex.</param>
    /// <returns>The Euler characteristic.</returns>
    public static int Of<TModule>(IChainComplex<TModule> complex)
    {
        ArgumentNullException.ThrowIfNull(complex);
        var sum = 0;

        for (var degree = 0; degree < complex.DegreeCount; degree++)
        {
            sum += degree % 2 == 0 ? complex.RankAt(degree) : -complex.RankAt(degree);
        }

        return sum;
    }
}
