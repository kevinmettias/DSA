namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The Vapnik-Chervonenkis dimension of a finite hypothesis class over a finite domain.</summary>
public static class VcDimension
{
    /// <summary>Computes the largest shattered subset of the domain.</summary>
    /// <param name="hypotheses">Each hypothesis as a bitmask over the domain points.</param>
    /// <param name="pointCount">The number of domain points, at most 20.</param>
    /// <returns>The VC dimension.</returns>
    public static int Of(IReadOnlyList<ulong> hypotheses, int pointCount)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        ArgumentOutOfRangeException.ThrowIfNegative(pointCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pointCount, 20);

        var dimension = 0;
        var subsets = 1 << pointCount;

        for (var mask = 0; mask < subsets; mask++)
        {
            var size = System.Numerics.BitOperations.PopCount((uint)mask);
            if (size <= dimension)
            {
                continue;
            }

            if (Shatters(hypotheses, pointCount, mask, size))
            {
                dimension = size;
            }
        }

        return dimension;
    }

    private static bool Shatters(IReadOnlyList<ulong> hypotheses, int pointCount, int subsetMask, int size)
    {
        var seen = new bool[1 << size];

        foreach (var hypothesis in hypotheses)
        {
            var projected = 0;
            var bit = 0;

            for (var point = 0; point < pointCount; point++)
            {
                if ((subsetMask & (1 << point)) == 0)
                {
                    continue;
                }

                if ((hypothesis & (1UL << point)) != 0)
                {
                    projected |= 1 << bit;
                }

                bit++;
            }

            seen[projected] = true;
        }

        return seen.All(value => value);
    }
}

/// <summary>The Sauer-Shelah growth bound on the number of distinct traces of a hypothesis class.</summary>
public static class SauerShelah
{
    /// <summary>The bound sum_{i=0}^{vc} C(points, i) on distinct labelings of points.</summary>
    /// <param name="points">The number of points.</param>
    /// <param name="vcDimension">The VC dimension of the class.</param>
    /// <returns>The Sauer-Shelah bound.</returns>
    public static long Bound(int points, int vcDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(points);
        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        var limit = Math.Min(points, vcDimension);
        long total = 0;

        for (var index = 0; index <= limit; index++)
        {
            total += Choose(points, index);
        }

        return total;
    }

    private static long Choose(int n, int k)
    {
        var result = 1L;
        for (var index = 1; index <= k; index++)
        {
            result = result * (n - index + 1) / index;
        }

        return result;
    }
}

/// <summary>Sample-complexity and concentration facts for PAC learning.</summary>
public static class PacLearning
{
    /// <summary>The uniform-convergence sample bound (8/eps^2)(d ln(16/eps) + 2 ln(2/delta)).</summary>
    /// <param name="epsilon">The accuracy parameter in (0, 1).</param>
    /// <param name="delta">The confidence parameter in (0, 1).</param>
    /// <param name="vcDimension">The VC dimension of the hypothesis class.</param>
    /// <returns>The sample size bound.</returns>
    public static double SampleBound(double epsilon, double delta, int vcDimension)
    {
        if (epsilon <= 0.0 || epsilon >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(epsilon), epsilon, "Epsilon must be in (0, 1).");
        }

        if (delta <= 0.0 || delta >= 1.0)
        {
            throw new ArgumentOutOfRangeException(nameof(delta), delta, "Delta must be in (0, 1).");
        }

        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        return (8.0 / (epsilon * epsilon))
            * ((vcDimension * Math.Log(16.0 / epsilon)) + (2.0 * Math.Log(2.0 / delta)));
    }
}

/// <summary>The bias-variance decomposition of a point's squared prediction error.</summary>
public static class BiasVariance
{
    /// <summary>Decomposes the mean squared prediction error at one point.</summary>
    /// <param name="predictions">One prediction per training sample.</param>
    /// <param name="target">The true value.</param>
    /// <returns>The squared bias, variance and total error.</returns>
    public static (double SquaredBias, double Variance, double Total) Decompose(
        IReadOnlyList<double> predictions, double target)
    {
        ArgumentNullException.ThrowIfNull(predictions);
        ArgumentOutOfRangeException.ThrowIfZero(predictions.Count);
        var mean = predictions.Average();
        var variance = predictions.Sum(value => (value - mean) * (value - mean)) / predictions.Count;
        var squaredBias = (mean - target) * (mean - target);
        var total = predictions.Sum(value => (value - target) * (value - target)) / predictions.Count;
        return (squaredBias, variance, total);
    }
}

/// <summary>The empirical Rademacher complexity of a finite class of real-valued hypotheses.</summary>
public static class RademacherComplexity
{
    /// <summary>Computes the empirical Rademacher complexity exactly over signs.</summary>
    /// <param name="hypothesisValues">One value vector per hypothesis over the sample.</param>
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
