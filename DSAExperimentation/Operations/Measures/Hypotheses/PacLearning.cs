namespace DSAExperimentation.Operations.Measures.Hypotheses;

/// <summary>
/// How many samples make every hypothesis's observed error close to its true error at once, by the
/// Vapnik-Chervonenkis inequality.
/// </summary>
public static class PacLearning
{
    private const double GrowthFactor = 4.0;
    private const double ExponentDivisor = 8.0;

    /// <summary>
    /// The least sample size m at which <see cref="FailureBound"/> is at most delta. The bound first
    /// grows with m and then falls for good, so every larger sample also meets it.
    /// </summary>
    /// <param name="epsilon">The accuracy parameter in (0, 1).</param>
    /// <param name="delta">The confidence parameter in (0, 1).</param>
    /// <param name="vcDimension">The VC dimension of the hypothesis class.</param>
    /// <returns>The sample size.</returns>
    /// <exception cref="OverflowException">Thrown when the sample size does not fit in 64 bits.</exception>
    public static long SampleBound(double epsilon, double delta, int vcDimension)
    {
        if (!(epsilon > 0.0 && epsilon < 1.0))
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon), epsilon, "Epsilon must be in (0, 1).");
        }

        if (!(delta > 0.0 && delta < 1.0))
        {
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Delta must be in (0, 1).");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        var target = Math.Log(delta);
        var tooFew = 0L;
        var enough = 1L;

        while (LogFailureBound(enough, epsilon, vcDimension) > target)
        {
            tooFew = enough;
            enough = checked(enough * 2);
        }

        while (enough - tooFew > 1)
        {
            var middle = tooFew + ((enough - tooFew) / 2);

            if (LogFailureBound(middle, epsilon, vcDimension) > target)
            {
                tooFew = middle;
            }
            else
            {
                enough = middle;
            }
        }

        return enough;
    }

    /// <summary>
    /// The bound min(1, 4 g(2m) exp(-ε²m/8)) on the probability that some hypothesis's observed error
    /// is more than epsilon away from its true error, where g is the Sauer-Shelah growth bound.
    /// </summary>
    /// <param name="samples">The sample size m.</param>
    /// <param name="epsilon">The deviation, above 0.</param>
    /// <param name="vcDimension">The VC dimension of the hypothesis class.</param>
    /// <returns>The bound, at most 1.</returns>
    public static double FailureBound(long samples, double epsilon, int vcDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(samples);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(epsilon);
        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        return Math.Min(1.0, Math.Exp(LogFailureBound(samples, epsilon, vcDimension)));
    }

    private static double LogFailureBound(long samples, double epsilon, int vcDimension) =>
        Math.Log(GrowthFactor) + LogGrowth(checked(2 * samples), vcDimension) - (epsilon * epsilon * samples / ExponentDivisor);

    // The logarithm of Σ_{i≤d} C(points, i), kept as the largest term so far times a small sum, since
    // the terms themselves leave the range of a double.
    private static double LogGrowth(long points, int vcDimension)
    {
        var logTerm = 0.0;
        var logLargest = 0.0;
        var sum = 1.0;

        for (var index = 1L; index <= Math.Min(points, vcDimension); index++)
        {
            logTerm += Math.Log((double)(points - index + 1) / index);

            if (logTerm > logLargest)
            {
                sum = (sum * Math.Exp(logLargest - logTerm)) + 1.0;
                logLargest = logTerm;
            }
            else
            {
                sum += Math.Exp(logTerm - logLargest);
            }
        }

        return logLargest + Math.Log(sum);
    }
}
