using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;
using Complex = DSAExperimentation.Domain.Mathematics.Algebra.Rings.Complex;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The finite quantum Fourier transform over a cyclic register.</summary>
public static class FourierTransformCircuit
{
    /// <summary>Applies the QFT matrix QFT[y, x] = exp(2π i x y / N) / √N.</summary>
    /// <param name="state">The input amplitudes.</param>
    /// <returns>The transformed amplitudes.</returns>
    public static Complex[] Apply(Complex[] state) => Transform(state, forward: true);

    /// <summary>Applies the inverse QFT.</summary>
    /// <param name="state">The input amplitudes.</param>
    /// <returns>The inverse-transformed amplitudes.</returns>
    public static Complex[] Inverse(Complex[] state) => Transform(state, forward: false);

    private static Complex[] Transform(Complex[] state, bool forward)
    {
        ArgumentNullException.ThrowIfNull(state);
        var count = state.Length;
        var scale = 1.0 / Math.Sqrt(count);

        if (BitOperations.IsPow2(count))
        {
            return FastTransform(state, forward, scale);
        }

        var result = new Complex[count];
        var sign = forward ? 1.0 : -1.0;

        for (var output = 0; output < count; output++)
        {
            var sum = Complex.Zero;
            for (var input = 0; input < count; input++)
            {
                var angle = sign * 2.0 * Math.PI * input * output / count;
                var phase = new Complex(Math.Cos(angle), Math.Sin(angle));
                sum += state[input] * phase;
            }

            result[output] = sum * scale;
        }

        return result;
    }

    // The quantum transform turns the other way from the classical one, whose inverse also divides by the size.
    private static Complex[] FastTransform(Complex[] state, bool forward, double scale)
    {
        var samples = Array.ConvertAll(state, amplitude => new System.Numerics.Complex(amplitude.Real, amplitude.Imaginary));
        var turned = forward ? FastFourierTransform.Inverse(samples) : FastFourierTransform.Forward(samples);
        var factor = forward ? scale * state.Length : scale;
        return Array.ConvertAll(turned, value => new Complex(value.Real * factor, value.Imaginary * factor));
    }
}
