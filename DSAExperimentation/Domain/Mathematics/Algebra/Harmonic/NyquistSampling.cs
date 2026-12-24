namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>Nyquist sampling facts: rate requirement, aliasing and bin spacing.</summary>
public static class NyquistSampling
{
    /// <summary>The rate that sampling must exceed for a band-limited signal of the given bandwidth.</summary>
    /// <param name="bandwidth">The one-sided bandwidth.</param>
    /// <returns>Twice the bandwidth.</returns>
    public static double NyquistRate(double bandwidth)
    {
        if (double.IsNaN(bandwidth) || bandwidth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bandwidth));
        }

        return 2 * bandwidth;
    }

    // At the Nyquist rate itself, a sine at the highest frequency of the band is 0 at every sample.
    /// <summary>Returns whether a sample rate determines a band-limited signal uniquely.</summary>
    /// <param name="bandwidth">The one-sided bandwidth: the highest frequency the signal may contain.</param>
    /// <param name="sampleRate">The sampling rate, positive.</param>
    /// <returns>True when the sample rate is above the Nyquist rate.</returns>
    public static bool IsDeterminedBySamples(double bandwidth, double sampleRate)
    {
        if (double.IsNaN(sampleRate) || sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        return sampleRate > NyquistRate(bandwidth);
    }

    /// <summary>Folds a frequency into the principal alias interval [0, sampleRate/2].</summary>
    /// <param name="frequency">The input frequency.</param>
    /// <param name="sampleRate">The sample rate, positive.</param>
    /// <returns>The nonnegative alias frequency.</returns>
    public static double AliasedFrequency(double frequency, double sampleRate)
    {
        if (double.IsNaN(frequency))
        {
            throw new ArgumentOutOfRangeException(nameof(frequency));
        }

        if (double.IsNaN(sampleRate) || sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        var folded = Math.Abs(frequency) % sampleRate;
        return folded > sampleRate / 2 ? sampleRate - folded : folded;
    }

    /// <summary>The frequency spacing between DFT bins.</summary>
    /// <param name="sampleRate">The sample rate, positive.</param>
    /// <param name="sampleCount">The positive sample count.</param>
    /// <returns>The bin spacing in hertz.</returns>
    public static double BinSpacing(double sampleRate, int sampleCount)
    {
        if (double.IsNaN(sampleRate) || sampleRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sampleRate));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleCount);
        return sampleRate / sampleCount;
    }
}
