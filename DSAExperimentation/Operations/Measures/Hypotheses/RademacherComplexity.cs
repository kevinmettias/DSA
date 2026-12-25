namespace DSAExperimentation.Operations.Measures.Hypotheses;

/// <summary>The empirical Rademacher complexity of a finite class of real-valued hypotheses.</summary>
public static class RademacherComplexity
{
    private const int LargestSample = 30;

    /// <summary>Computes the empirical Rademacher complexity exactly over signs.</summary>
    /// <param name="hypothesisValues">One value vector per hypothesis over the sample, which has at most 30 points.</param>
    /// <returns>The empirical Rademacher complexity.</returns>
    public static double Empirical(IReadOnlyList<double[]> hypothesisValues)
    {
        ArgumentNullException.ThrowIfNull(hypothesisValues);
        if (hypothesisValues.Count == 0)
        {
            throw new ArgumentException("The hypothesis class must be nonempty.", nameof(hypothesisValues));
        }

        var samples = hypothesisValues[0].Length;
        if (samples == 0 || hypothesisValues.Any(values => values.Length != samples))
        {
            throw new ArgumentException("Every hypothesis must have the same nonzero sample length.", nameof(hypothesisValues));
        }

        if (samples > LargestSample)
        {
            throw new ArgumentException(
                $"Every pattern of signs is tried, so the sample may have at most {LargestSample} points.", nameof(hypothesisValues));
        }

        var signCount = 1 << samples;
        var total = 0.0;

        for (var signMask = 0; signMask < signCount; signMask++)
        {
            var best = double.NegativeInfinity;

            foreach (var values in hypothesisValues)
            {
                var sum = 0.0;

                for (var index = 0; index < samples; index++)
                {
                    var sign = (signMask & (1 << index)) != 0 ? 1.0 : -1.0;
                    sum += sign * values[index];
                }

                best = Math.Max(best, sum);
            }

            total += best / samples;
        }

        return total / signCount;
    }
}
