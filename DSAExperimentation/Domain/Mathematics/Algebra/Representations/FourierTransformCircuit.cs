using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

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
        var result = new Complex[count];
        var scale = 1.0 / Math.Sqrt(count);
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
}
