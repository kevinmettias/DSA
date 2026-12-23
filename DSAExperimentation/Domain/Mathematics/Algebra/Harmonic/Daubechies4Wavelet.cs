namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>The orthonormal Daubechies-4 multiresolution wavelet transform with periodic boundaries.</summary>
public static class Daubechies4Wavelet
{
    private static readonly double Scale = 1.0 / (4.0 * Math.Sqrt(2.0));
    private static readonly double[] LowPass =
    [
        (1.0 + Math.Sqrt(3.0)) * Scale,
        (3.0 + Math.Sqrt(3.0)) * Scale,
        (3.0 - Math.Sqrt(3.0)) * Scale,
        (1.0 - Math.Sqrt(3.0)) * Scale,
    ];
    private static readonly double[] HighPass =
    [
        LowPass[3], -LowPass[2], LowPass[1], -LowPass[0],
    ];

    /// <summary>Applies the forward D4 transform.</summary>
    /// <param name="signal">A power-of-two sequence of length at least four.</param>
    /// <returns>The approximation and detail coefficients, coarsest first.</returns>
    public static double[] Forward(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ValidateLength(signal.Count);
        return ForwardRecursive(signal.ToArray());
    }

    /// <summary>Applies the inverse D4 transform.</summary>
    /// <param name="coefficients">The D4 coefficients.</param>
    /// <returns>The reconstructed signal.</returns>
    public static double[] Inverse(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        ValidateLength(coefficients.Count);
        return InverseRecursive(coefficients.ToArray());
    }

    private static double[] ForwardRecursive(double[] signal)
    {
        if (signal.Length == 4)
        {
            return LevelForward(signal);
        }

        var half = signal.Length / 2;
        var level = LevelForward(signal);
        var coarse = ForwardRecursive(level[..half]);
        var result = new double[signal.Length];
        Array.Copy(coarse, result, half);
        Array.Copy(level, half, result, half, half);
        return result;
    }

    private static double[] LevelForward(double[] signal)
    {
        var length = signal.Length;
        var half = length / 2;
        var result = new double[length];
        for (var k = 0; k < half; k++)
        {
            var approximation = 0.0;
            var detail = 0.0;
            for (var j = 0; j < 4; j++)
            {
                var sample = signal[(2 * k + j) % length];
                approximation += LowPass[j] * sample;
                detail += HighPass[j] * sample;
            }

            result[k] = approximation;
            result[half + k] = detail;
        }

        return result;
    }

    private static double[] InverseRecursive(double[] coefficients)
    {
        if (coefficients.Length == 4)
        {
            return LevelInverse(coefficients);
        }

        var half = coefficients.Length / 2;
        var approximation = InverseRecursive(coefficients[..half]);
        var details = coefficients[half..];
        var recombined = new double[coefficients.Length];
        Array.Copy(approximation, 0, recombined, 0, half);
        Array.Copy(details, 0, recombined, half, half);
        return LevelInverse(recombined);
    }

    private static double[] LevelInverse(double[] coefficients)
    {
        var half = coefficients.Length / 2;
        var result = new double[coefficients.Length];
        for (var k = 0; k < half; k++)
        {
            var approximation = coefficients[k];
            var detail = coefficients[half + k];
            for (var j = 0; j < 4; j++)
            {
                result[(2 * k + j) % coefficients.Length] += (LowPass[j] * approximation) + (HighPass[j] * detail);
            }
        }

        return result;
    }

    private static void ValidateLength(int length)
    {
        if (length < 4 || (length & (length - 1)) != 0)
        {
            throw new ArgumentException("The D4 transform length must be a power of two of at least four.");
        }
    }
}
