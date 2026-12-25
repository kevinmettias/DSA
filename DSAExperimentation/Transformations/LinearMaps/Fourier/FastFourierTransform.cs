using System.Numerics;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

// The transform over complex numbers, as most callers want it: a line whose length is a power of two, in halves. What works
// it out is HalvingInPlace, and PairOf offers any other way.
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

        var length = left.Count + right.Count - 1;
        var size = (int)BitOperations.RoundUpToPowerOf2((uint)length);

        return [.. PairOf(size).Convolve(Padded(left, size), Padded(right, size)).Take(length).Select(value => value.Real)];
    }

    /// <summary>Finds the transform of one length, for whoever transforms many lines of it.</summary>
    /// <param name="length">The length, a power of two.</param>
    /// <returns>The transform and its inverse, with their roots worked out once.</returns>
    /// <exception cref="ArgumentException">The length is not a power of two.</exception>
    public static FourierPair<OperatorArithmetic<Complex>, Complex, HalvingInPlace<OperatorArithmetic<Complex>, Complex>> PairOf(int length) =>
        PairOf<HalvingInPlace<OperatorArithmetic<Complex>, Complex>>(length);

    // Each root of one is worked out by itself. Made by multiplying the last by a step they would carry the rounding of all
    // before them, and the error of the transform would grow with its length instead of with its logarithm.
    /// <summary>Finds the transform of one length, worked out in a way of the caller's choice.</summary>
    /// <typeparam name="TTransform">How the transform is worked out.</typeparam>
    /// <param name="length">A length that <typeparamref name="TTransform"/> takes.</param>
    /// <returns>The transform and its inverse.</returns>
    /// <exception cref="ArgumentException"><typeparamref name="TTransform"/> does not take the length.</exception>
    public static FourierPair<OperatorArithmetic<Complex>, Complex, TTransform> PairOf<TTransform>(int length)
        where TTransform : struct, IFourierTransform<Complex> =>
        new([.. Enumerable.Range(0, length).Select(power => Complex.FromPolarCoordinates(1, -2 * Math.PI * power / length))]);

    private static Complex[] Padded(IReadOnlyList<double> values, int size)
    {
        var padded = new Complex[size];

        for (var index = 0; index < values.Count; index++)
        {
            padded[index] = values[index];
        }

        return padded;
    }

    private static Complex[] Transform(IReadOnlyList<Complex> input, bool inverse)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (input.Count == 0)
        {
            return [];
        }

        if (!BitOperations.IsPow2(input.Count))
        {
            throw new ArgumentException("The FFT length must be a power of two.", nameof(input));
        }

        var pair = PairOf(input.Count);
        Complex[] values = [.. input];
        return inverse ? pair.Inverse(values) : pair.Forward(values);
    }
}
