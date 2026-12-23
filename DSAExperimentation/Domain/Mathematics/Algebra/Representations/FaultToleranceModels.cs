namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite repetition-code fault-tolerance error-rate relations.</summary>
public static class FaultToleranceModels
{
    /// <summary>The majority logical error rate of an odd-distance repetition code.</summary>
    /// <param name="physicalErrorRate">The physical bit-flip error rate in [0, 1].</param>
    /// <param name="codeDistance">The odd code distance, at least three.</param>
    /// <returns>The probability that at least half the physical bits fail.</returns>
    public static double RepetitionLogicalErrorRate(double physicalErrorRate, int codeDistance = 3)
    {
        if (double.IsNaN(physicalErrorRate) || physicalErrorRate < 0 || physicalErrorRate > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(physicalErrorRate));
        }

        if (codeDistance < 3 || codeDistance % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(codeDistance));
        }

        var majority = (codeDistance + 1) / 2;
        var probability = 0.0;
        for (var errors = majority; errors <= codeDistance; errors++)
        {
            probability += Binomial(codeDistance, errors)
                * Math.Pow(physicalErrorRate, errors)
                * Math.Pow(1 - physicalErrorRate, codeDistance - errors);
        }

        return probability;
    }

    /// <summary>The repetition-code threshold below which increasing distance improves reliability.</summary>
    /// <returns>The threshold 1/2.</returns>
    public static double RepetitionThreshold => 0.5;

    private static double Binomial(int n, int k)
    {
        var result = 1.0;
        for (var index = 1; index <= k; index++)
        {
            result = result * (n - index + 1) / index;
        }

        return result;
    }
}
