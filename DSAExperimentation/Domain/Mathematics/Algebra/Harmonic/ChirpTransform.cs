using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

// Bluestein (1970). The product nk in the transform's angles is half of n² + k² - (k - n)², which turns the
// transform into a convolution with a chirp, a wave whose frequency rises evenly. A convolution may be padded to
// any length, so it goes by the transform of the next power of two, whatever the length asked for: a prime costs
// about six times what its power of two would, and not its square.
/// <summary>The discrete Fourier transform of any length.</summary>
public static class ChirpTransform
{
    /// <summary>Applies the forward transform.</summary>
    /// <param name="input">The samples, any number of them.</param>
    /// <returns>As many coefficients.</returns>
    public static Complex[] Forward(IReadOnlyList<Complex> input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return input.Count == 0 || BitOperations.IsPow2(input.Count) ? FastFourierTransform.Forward(input) : ByConvolution(input);
    }

    /// <summary>Applies the normalized inverse transform.</summary>
    /// <param name="input">The coefficients, any number of them.</param>
    /// <returns>As many samples.</returns>
    public static Complex[] Inverse(IReadOnlyList<Complex> input)
    {
        ArgumentNullException.ThrowIfNull(input);

        // The transform of the conjugates is the conjugate of the inverse one, but for the length.
        return [.. Forward([.. input.Select(Complex.Conjugate)]).Select(value => Complex.Conjugate(value) / input.Count)];
    }

    private static Complex[] ByConvolution(IReadOnlyList<Complex> input)
    {
        var length = input.Count;
        var size = (int)BitOperations.RoundUpToPowerOf2((uint)((2 * length) - 1));

        // The angle -πn²/length, with the square taken modulo 2 · length, which leaves the angle exact for any n.
        Complex[] chirp = [.. Enumerable.Range(0, length).Select(index => Complex.FromPolarCoordinates(1, -Math.PI * ((long)index * index % (2L * length)) / length))];
        var (samples, wave) = (new Complex[size], new Complex[size]);

        for (var index = 0; index < length; index++)
        {
            samples[index] = input[index] * chirp[index];
            wave[index] = wave[(size - index) % size] = Complex.Conjugate(chirp[index]);
        }

        var (product, factor) = (FastFourierTransform.Forward(samples), FastFourierTransform.Forward(wave));

        for (var index = 0; index < size; index++)
        {
            product[index] *= factor[index];
        }

        return [.. FastFourierTransform.Inverse(product).Take(length).Select((value, index) => value * chirp[index])];
    }
}
