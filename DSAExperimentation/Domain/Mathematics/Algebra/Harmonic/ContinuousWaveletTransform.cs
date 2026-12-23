namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>Finite continuous-wavelet transform samples using the Mexican-hat wavelet.</summary>
public static class ContinuousWaveletTransform
{
    /// <summary>Evaluates the Mexican-hat wavelet at one translation and scale.</summary>
    /// <param name="signal">The signal samples.</param>
    /// <param name="translation">The translation center in sample coordinates.</param>
    /// <param name="scale">The positive scale.</param>
    /// <returns>The wavelet coefficient.</returns>
    public static double MexicanHat(IReadOnlyList<double> signal, double translation, double scale)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        if (double.IsNaN(scale) || scale <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(scale));
        }

        var sum = 0.0;
        for (var index = 0; index < signal.Count; index++)
        {
            var x = (index - translation) / scale;
            var wavelet = (1.0 - (x * x)) * Math.Exp(-(x * x) / 2.0);
            sum += signal[index] * wavelet;
        }

        return sum / Math.Sqrt(scale);
    }
}
