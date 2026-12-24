using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

/// <summary>A radix-2 Cooley-Tukey fast Fourier transform over complex sequences.</summary>
public static class FastFourierTransform
{
    /// <summary>Applies the forward discrete Fourier transform to a power-of-two-length sequence.</summary>
    /// <param name="input">The complex input samples.</param>
    /// <returns>The transformed coefficients.</returns>
    public static Complex[] Forward(IReadOnlyList<Complex> input) => Transform(input, inverse: false);

    /// <summary>Applies the normalized inverse discrete Fourier transform.</summary>
    /// <param name="input">The frequency coefficients.</param>
    /// <returns>The reconstructed samples.</returns>
    public static Complex[] Inverse(IReadOnlyList<Complex> input) => Transform(input, inverse: true);

    /// <summary>Transforms a real sequence after lifting it to complex samples.</summary>
    /// <param name="input">The real input samples.</param>
    /// <returns>The forward transform.</returns>
    public static Complex[] ForwardReal(IReadOnlyList<double> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return Forward(input.Select(value => new Complex(value, 0)).ToArray());
    }

    /// <summary>Computes a linear convolution through zero-padded FFTs.</summary>
    /// <param name="left">The first real sequence.</param>
    /// <param name="right">The second real sequence.</param>
    /// <returns>The linear convolution of length left + right - 1.</returns>
    public static double[] Convolve(IReadOnlyList<double> left, IReadOnlyList<double> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (left.Count == 0 || right.Count == 0)
        {
            throw new ArgumentException("Convolution needs nonempty sequences.");
        }

        var resultLength = left.Count + right.Count - 1;
        var size = 1;
        while (size < resultLength)
        {
            size <<= 1;
        }

        var a = new Complex[size];
        var b = new Complex[size];
        for (var index = 0; index < left.Count; index++)
        {
            a[index] = new Complex(left[index], 0);
        }

        for (var index = 0; index < right.Count; index++)
        {
            b[index] = new Complex(right[index], 0);
        }

        var product = Transform(a, inverse: false);
        var rightTransform = Transform(b, inverse: false);
        for (var index = 0; index < size; index++)
        {
            product[index] *= rightTransform[index];
        }

        var convolution = Transform(product, inverse: true);
        var result = new double[resultLength];
        for (var index = 0; index < resultLength; index++)
        {
            result[index] = convolution[index].Real;
        }

        return result;
    }

    private static Complex[] Transform(IReadOnlyList<Complex> input, bool inverse)
    {
        ArgumentNullException.ThrowIfNull(input);
        var length = input.Count;
        if (length == 0)
        {
            return [];
        }

        if ((length & (length - 1)) != 0)
        {
            throw new ArgumentException("The FFT length must be a power of two.", nameof(input));
        }

        var values = input.ToArray();
        for (int index = 1, reversed = 0; index < length; index++)
        {
            var bit = length >> 1;
            while ((reversed & bit) != 0)
            {
                reversed ^= bit;
                bit >>= 1;
            }

            reversed ^= bit;
            if (index < reversed)
            {
                (values[index], values[reversed]) = (values[reversed], values[index]);
            }
        }

        // Each root of one is worked out by itself. Made by multiplying the last by a step they would carry the rounding
        // of all before them, and the error of the transform would grow with its length instead of with its logarithm.
        Complex[] roots = [.. Enumerable.Range(0, length / 2).Select(index => Complex.FromPolarCoordinates(1, (inverse ? 2 : -2) * Math.PI * index / length))];
        for (var block = 2; block <= length; block <<= 1)
        {
            var half = block / 2;
            for (var start = 0; start < length; start += block)
            {
                for (var offset = 0; offset < half; offset++)
                {
                    var even = values[start + offset];
                    var odd = values[start + offset + half] * roots[offset * (length / block)];
                    values[start + offset] = even + odd;
                    values[start + offset + half] = even - odd;
                }
            }
        }

        if (inverse)
        {
            for (var index = 0; index < length; index++)
            {
                values[index] /= length;
            }
        }

        return values;
    }
}
