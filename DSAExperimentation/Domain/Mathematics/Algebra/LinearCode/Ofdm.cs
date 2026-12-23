using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

/// <summary>Orthogonal frequency-division multiplexing over an FFT.</summary>
public static class Ofdm
{
    /// <summary>Modulates frequency-domain symbols into time samples by the inverse FFT.</summary>
    /// <param name="subcarriers">The complex subcarrier symbols, power-of-two count.</param>
    /// <returns>The time-domain samples.</returns>
    public static Complex[] Modulate(IReadOnlyList<Complex> subcarriers) =>
        FastFourierTransform.Inverse(subcarriers);

    /// <summary>Demodulates time samples back to subcarrier symbols by the FFT.</summary>
    /// <param name="samples">The time-domain samples, power-of-two count.</param>
    /// <returns>The subcarrier symbols.</returns>
    public static Complex[] Demodulate(IReadOnlyList<Complex> samples) =>
        FastFourierTransform.Forward(samples);
}
