using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>Discrete uncertainty facts relating time and frequency localization.</summary>
public static class UncertaintyPrinciple
{
    /// <summary>Computes the product of time and frequency support sizes.</summary>
    /// <param name="signal">The nonzero finite signal.</param>
    /// <param name="tolerance">The fraction of the largest magnitude up to which an entry counts as zero.</param>
    /// <returns>The support product, at least the transform length.</returns>
    public static int SupportProduct(IReadOnlyList<Complex> signal, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tolerance);
        if (signal.All(value => value == Complex.Zero))
        {
            throw new ArgumentException("The signal must have positive energy.", nameof(signal));
        }

        return Support(signal, tolerance) * Support(FastFourierTransform.Forward(signal), tolerance);
    }

    /// <summary>Computes the sum of time and frequency Shannon entropies of the energy distribution.</summary>
    /// <param name="signal">The nonzero finite signal.</param>
    /// <returns>The entropy sum, at least log(n).</returns>
    public static double EntropicSum(IReadOnlyList<Complex> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        if (signal.Count == 0)
        {
            throw new ArgumentException("The signal must be nonempty.", nameof(signal));
        }

        var timeEnergy = signal.Sum(value => value.Magnitude * value.Magnitude);
        if (timeEnergy <= 0)
        {
            throw new ArgumentException("The signal must have positive energy.", nameof(signal));
        }

        var spectrum = FastFourierTransform.Forward(signal);
        var frequencyEnergy = spectrum.Sum(value => value.Magnitude * value.Magnitude);
        var timeEntropy = Entropy(signal.Select(value => value.Magnitude * value.Magnitude / timeEnergy));
        var frequencyEntropy = Entropy(spectrum.Select(value => value.Magnitude * value.Magnitude / frequencyEnergy));
        return timeEntropy + frequencyEntropy;
    }

    private static int Support(IReadOnlyList<Complex> values, double tolerance)
    {
        var threshold = tolerance * values.Max(value => value.Magnitude);

        return values.Count(value => value.Magnitude > threshold);
    }

    private static double Entropy(IEnumerable<double> probabilities)
    {
        var sum = 0.0;
        foreach (var probability in probabilities)
        {
            if (probability > 0)
            {
                sum -= probability * Math.Log(probability);
            }
        }

        return sum;
    }
}
