namespace DSAExperimentation.Products.Sequences.Filtering;

/// <summary>Audio sample-rate conversion by linear interpolation.</summary>
public static class Resampling
{
    /// <summary>Resamples a sequence to a new length by linear interpolation.</summary>
    /// <param name="samples">The source samples.</param>
    /// <param name="newLength">The target sample count.</param>
    /// <returns>The resampled sequence.</returns>
    public static double[] Linear(IReadOnlyList<double> samples, int newLength)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentOutOfRangeException.ThrowIfNegative(newLength);

        if (newLength == 0)
        {
            return [];
        }

        if (samples.Count == 0)
        {
            throw new ArgumentException("Cannot resample an empty sequence to a nonzero length.", nameof(samples));
        }

        if (newLength == 1)
        {
            return [samples[0]];
        }

        var result = new double[newLength];
        var step = (samples.Count - 1) / (double)(newLength - 1);

        for (var index = 0; index < newLength; index++)
        {
            var position = index * step;
            var left = (int)Math.Floor(position);
            var right = Math.Min(left + 1, samples.Count - 1);
            var fraction = position - left;
            result[index] = (samples[left] * (1.0 - fraction)) + (samples[right] * fraction);
        }

        return result;
    }
}
