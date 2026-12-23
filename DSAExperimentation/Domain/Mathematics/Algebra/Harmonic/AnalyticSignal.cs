using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>The analytic signal built from a real signal's one-sided spectrum.</summary>
public static class AnalyticSignal
{
    /// <summary>Computes the complex analytic signal whose real part is the input.</summary>
    /// <param name="signal">A nonempty real signal whose length is a power of two.</param>
    /// <returns>The analytic signal.</returns>
    public static Complex[] Of(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        var length = signal.Count;
        var spectrum = FastFourierTransform.ForwardReal(signal);
        if (length > 1)
        {
            var positiveEnd = (length - 1) / 2;
            for (var frequency = 1; frequency <= positiveEnd; frequency++)
            {
                spectrum[frequency] *= 2;
            }

            var negativeStart = (length / 2) + 1;
            for (var frequency = negativeStart; frequency < length; frequency++)
            {
                spectrum[frequency] = Complex.Zero;
            }
        }

        return FastFourierTransform.Inverse(spectrum);
    }
}
