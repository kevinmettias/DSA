namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Finite repetition-code fault-tolerance error-rate relations.</summary>
public static class FaultToleranceModels
{
    /// <summary>The majority logical error rate of an odd-distance repetition code.</summary>
    /// <param name="physicalErrorRate">The physical bit-flip error rate in [0, 1].</param>
    /// <param name="codeDistance">The odd code distance, at least three.</param>
    /// <returns>The probability that more than half the physical bits fail.</returns>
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

        if (physicalErrorRate is 0.0 or 1.0)
        {
            return physicalErrorRate;
        }

        // The binomial coefficients outgrow a double long before their products with the powers become large, so the
        // products are formed from logarithms.
        var majority = (codeDistance + 1) / 2;
        var (failure, success) = (Math.Log(physicalErrorRate), Math.Log(1 - physicalErrorRate));
        var choices = 0.0;
        var probability = 0.0;
        for (var errors = 1; errors <= codeDistance; errors++)
        {
            choices += Math.Log((codeDistance - errors + 1.0) / errors);
            if (errors >= majority)
            {
                probability += Math.Exp(choices + (errors * failure) + ((codeDistance - errors) * success));
            }
        }

        return Math.Min(1.0, probability);
    }

    /// <summary>The repetition-code threshold below which increasing distance improves reliability.</summary>
    /// <returns>The threshold 1/2.</returns>
    public static double RepetitionThreshold => 0.5;
}
