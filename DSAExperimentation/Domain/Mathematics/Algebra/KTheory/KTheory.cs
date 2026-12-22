using DSAExperimentation.Domain.Mathematics.Algebra.Grothendieck;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.KTheory;

// Finite K-teory shadow: the K_0 Euler characteristic is U16's alternating chain-rank sum, the
// Fredholm index is nullity minus cokernel dimension, and the alternating sum of Betti numbers
// agrees with the Euler characteristic for finite complexes. The analytic K-theory of C*-algebras
// stays modeled.
/// <summary>Finite K-theory and Fredholm-index computations.</summary>
public static class KTheory
{
    /// <summary>The K_0 class of a finite chain complex: its Euler characteristic.</summary>
    /// <typeparam name="TModule">The chain complex's module type.</typeparam>
    /// <param name="complex">The finite chain complex.</param>
    /// <returns>The alternating rank sum.</returns>
    public static int ChainEulerCharacteristic<TModule>(IChainComplex<TModule> complex) =>
        EulerCharacteristic.Of(complex);

    /// <summary>The Fredholm index of an operator: kernel dimension minus cokernel dimension.</summary>
    /// <param name="kernelDimension">The nullity.</param>
    /// <param name="cokernelDimension">The cokernel dimension.</param>
    /// <returns>The index.</returns>
    public static int FredholmIndex(int kernelDimension, int cokernelDimension) =>
        kernelDimension - cokernelDimension;

    /// <summary>The alternating sum of Betti numbers, the homology Euler characteristic.</summary>
    /// <param name="bettiNumbers">The Betti numbers by degree.</param>
    /// <returns>The alternating sum.</returns>
    public static int HomologyEulerCharacteristic(IReadOnlyList<int> bettiNumbers)
    {
        ArgumentNullException.ThrowIfNull(bettiNumbers);
        var sum = 0;

        for (var degree = 0; degree < bettiNumbers.Count; degree++)
        {
            sum += degree % 2 == 0 ? bettiNumbers[degree] : -bettiNumbers[degree];
        }

        return sum;
    }
}
