namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

// The orthonormal DCT-II and its inverse DCT-III over a finite real sequence: the cosine basis
// cos(pi/N (n + 1/2) k) weighted by sqrt(1/N) for k = 0 and sqrt(2/N) otherwise. It is the finite
// orthogonal-basis cousin of FiniteFourier's DFT; image and audio transforms stay on this side of
// the structural/numerical line.
/// <summary>The orthonormal discrete cosine transform and its inverse.</summary>
public static class DiscreteCosineTransform
{
    /// <summary>Applies the orthonormal DCT-II.</summary>
    /// <param name="signal">The input sequence.</param>
    /// <returns>The orthonormal DCT-II coefficients.</returns>
    public static double[] Forward(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        var count = signal.Count;
        var result = new double[count];

        for (var frequency = 0; frequency < count; frequency++)
        {
            var sum = 0.0;

            for (var position = 0; position < count; position++)
            {
                sum += signal[position] * Math.Cos(Math.PI * frequency * (position + 0.5) / count);
            }

            result[frequency] = Normalization(count, frequency) * sum;
        }

        return result;
    }

    /// <summary>Applies the inverse DCT-III.</summary>
    /// <param name="coefficients">The orthonormal DCT-II coefficients.</param>
    /// <returns>The reconstructed sequence.</returns>
    public static double[] Inverse(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        var count = coefficients.Count;
        var result = new double[count];

        for (var position = 0; position < count; position++)
        {
            var sum = 0.0;

            for (var frequency = 0; frequency < count; frequency++)
            {
                sum += Normalization(count, frequency)
                    * coefficients[frequency]
                    * Math.Cos(Math.PI * frequency * (position + 0.5) / count);
            }

            result[position] = sum;
        }

        return result;
    }

    private static double Normalization(int count, int frequency) =>
        Math.Sqrt((frequency == 0 ? 1.0 : 2.0) / count);
}
