namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Matched filtering as a correlation detector.</summary>
public static class MatchedFilter
{
    /// <summary>Correlates a received signal with a template.</summary>
    /// <param name="signal">The received samples.</param>
    /// <param name="template">The template samples.</param>
    /// <returns>The inner product.</returns>
    public static double Correlate(IReadOnlyList<double> signal, IReadOnlyList<double> template)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ArgumentNullException.ThrowIfNull(template);
        if (signal.Count == 0 || signal.Count != template.Count)
        {
            throw new ArgumentException("Signal and template must be nonempty and of equal length.");
        }

        var sum = 0.0;
        for (var index = 0; index < signal.Count; index++)
        {
            sum += signal[index] * template[index];
        }

        return sum;
    }

    /// <summary>Decides whether the correlation exceeds a threshold.</summary>
    /// <param name="signal">The received samples.</param>
    /// <param name="template">The template samples.</param>
    /// <param name="threshold">The detection threshold.</param>
    /// <returns>True when the correlation is at least the threshold.</returns>
    public static bool Detect(IReadOnlyList<double> signal, IReadOnlyList<double> template, double threshold) =>
        Correlate(signal, template) >= threshold;

    /// <summary>The matched-filter output signal-to-noise ratio 2E/N0.</summary>
    /// <param name="signalEnergy">The template energy, nonnegative.</param>
    /// <param name="noisePowerSpectralDensity">The positive noise density N0.</param>
    /// <returns>The output SNR.</returns>
    public static double OutputSnr(double signalEnergy, double noisePowerSpectralDensity)
    {
        if (double.IsNaN(signalEnergy) || signalEnergy < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(signalEnergy));
        }

        if (double.IsNaN(noisePowerSpectralDensity) || noisePowerSpectralDensity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(noisePowerSpectralDensity));
        }

        return 2 * signalEnergy / noisePowerSpectralDensity;
    }
}
