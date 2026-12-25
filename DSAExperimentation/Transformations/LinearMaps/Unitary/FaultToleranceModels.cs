using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Transformations.LinearMaps.Unitary;

/// <summary>Finite repetition-code fault-tolerance error-rate relations.</summary>
public static class FaultToleranceModels
{
    /// <summary>The majority logical error rate of an odd-distance repetition code.</summary>
    /// <param name="physicalErrorRate">The physical bit-flip error rate.</param>
    /// <param name="codeDistance">The odd code distance, at least three.</param>
    /// <returns>The probability that more than half the physical bits fail.</returns>
    public static UnitInterval RepetitionLogicalErrorRate(UnitInterval physicalErrorRate, int codeDistance = 3)
    {
        if (codeDistance < 3 || codeDistance % 2 == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(codeDistance));
        }

        if (!physicalErrorRate.IsInside)
        {
            return physicalErrorRate;
        }

        // The binomial coefficients outgrow a double long before their products with the powers become large, so the
        // products are formed from logarithms.
        var majority = (codeDistance + 1) / 2;
        var (failure, success) = (Math.Log(physicalErrorRate), Math.Log(physicalErrorRate.Complement));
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

        return new UnitInterval(Math.Min(1.0, probability));
    }

    /// <summary>The repetition-code threshold below which increasing distance improves reliability.</summary>
    /// <returns>The threshold 1/2.</returns>
    public static double RepetitionThreshold => 0.5;
}
