using DSAExperimentation.Domain.Mathematics.Algebra.KTheory;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite Atiyah-Singer index/Euler-characteristic witness.</summary>
public static class IndexSpine
{
    /// <summary>The Fredholm index as the alternating sum of Betti numbers.</summary>
    /// <param name="bettiNumbers">Finite Betti numbers.</param>
    /// <returns>The topological characteristic number.</returns>
    public static int AtiyahSingerWitness(IReadOnlyList<int> bettiNumbers)
    {
        ArgumentNullException.ThrowIfNull(bettiNumbers);
        var alternating = 0;
        for (var index = 0; index < bettiNumbers.Count; index++)
        {
            alternating += (index % 2 == 0 ? 1 : -1) * bettiNumbers[index];
        }

        var kTheoryTopological = DSAExperimentation.Domain.Mathematics.Algebra.KTheory.KTheory
            .HomologyEulerCharacteristic(bettiNumbers);
        if (kTheoryTopological != alternating)
        {
            throw new InvalidOperationException("Analytic and K-theory topological index witnesses disagree.");
        }

        return alternating;
    }

    /// <summary>Compares the analytic Fredholm index with the topological alternating sum.</summary>
    /// <param name="kernelDimension">The kernel dimension.</param>
    /// <param name="cokernelDimension">The cokernel dimension.</param>
    /// <param name="bettiNumbers">The Betti numbers.</param>
    /// <returns>True when analytic and topological indices agree.</returns>
    public static bool MatchesTopologicalIndex(
        int kernelDimension, int cokernelDimension, IReadOnlyList<int> bettiNumbers) =>
        (kernelDimension - cokernelDimension) == AtiyahSingerWitness(bettiNumbers);
}
