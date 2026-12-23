namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>The orthonormal Haar multiresolution wavelet transform.</summary>
public static class HaarWavelet
{
    /// <summary>Applies the forward orthonormal Haar transform.</summary>
    /// <param name="signal">A sequence whose length is a power of two.</param>
    /// <returns>The approximation and detail coefficients, coarsest first.</returns>
    public static double[] Forward(IReadOnlyList<double> signal)
    {
        ArgumentNullException.ThrowIfNull(signal);
        ValidateLength(signal.Count);
        return ForwardRecursive(signal.ToArray());
    }

    /// <summary>Applies the inverse orthonormal Haar transform.</summary>
    /// <param name="coefficients">The Haar coefficients.</param>
    /// <returns>The reconstructed sequence.</returns>
    public static double[] Inverse(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        ValidateLength(coefficients.Count);
        return InverseRecursive(coefficients.ToArray());
    }

    private static double[] ForwardRecursive(double[] signal)
    {
        var length = signal.Length;
        if (length == 1)
        {
            return [signal[0]];
        }

        var half = length / 2;
        var averages = new double[half];
        var differences = new double[half];
        var scale = 1 / Math.Sqrt(2);
        for (var index = 0; index < half; index++)
        {
            var first = signal[2 * index];
            var second = signal[(2 * index) + 1];
            averages[index] = (first + second) * scale;
            differences[index] = (first - second) * scale;
        }

        var coarse = ForwardRecursive(averages);
        var result = new double[length];
        Array.Copy(coarse, result, half);
        Array.Copy(differences, 0, result, half, half);
        return result;
    }

    private static double[] InverseRecursive(double[] coefficients)
    {
        var length = coefficients.Length;
        if (length == 1)
        {
            return [coefficients[0]];
        }

        var half = length / 2;
        var coarse = new double[half];
        Array.Copy(coefficients, coarse, half);
        var averages = InverseRecursive(coarse);
        var result = new double[length];
        var scale = 1 / Math.Sqrt(2);
        for (var index = 0; index < half; index++)
        {
            var detail = coefficients[half + index];
            result[2 * index] = (averages[index] + detail) * scale;
            result[(2 * index) + 1] = (averages[index] - detail) * scale;
        }

        return result;
    }

    private static void ValidateLength(int length)
    {
        if (length == 0 || (length & (length - 1)) != 0)
        {
            throw new ArgumentException("The Haar transform length must be a positive power of two.");
        }
    }
}
