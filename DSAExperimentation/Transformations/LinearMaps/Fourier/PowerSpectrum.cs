using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

namespace DSAExperimentation.Transformations.LinearMaps.Fourier;

/// <summary>How the power of a signal is spread over the frequencies.</summary>
/// <param name="Frequencies">The frequencies, from 0 to half the sample rate.</param>
/// <param name="Densities">The power for each unit of frequency there. Summed over the frequencies' spacing it is the mean square of the signal.</param>
public sealed record SpectralDensity(IReadOnlyList<double> Frequencies, IReadOnlyList<double> Densities);

// The squared transform of one stretch of noise is itself noise, as large as what it measures however long the
// stretch, since a longer one only gives more frequencies. Welch (1967) cuts the signal into pieces and takes the
// mean of theirs. The pieces overlap by half so that what one window fades out the next has in full.
/// <summary>The power spectrum of a signal, from the mean over windowed pieces.</summary>
public static class PowerSpectrum
{
    /// <summary>Measures the spectrum of a real signal.</summary>
    /// <typeparam name="TWindow">The window.</typeparam>
    /// <param name="samples">The signal.</param>
    /// <param name="sampleRate">How many samples there are in a unit of time.</param>
    /// <param name="pieceLength">How many samples a piece has: more tell frequencies better apart, fewer leave more pieces and less noise.</param>
    /// <param name="window">The window of each piece.</param>
    /// <returns>The density at half as many frequencies as a piece has samples, and one more.</returns>
    public static SpectralDensity Of<TWindow>(IReadOnlyList<double> samples, double sampleRate, int pieceLength, TWindow window)
        where TWindow : struct, IWindow
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleRate);
        ArgumentOutOfRangeException.ThrowIfLessThan(pieceLength, 2);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pieceLength, samples.Count);

        // The window's end is the next piece's beginning, so it is the sample after the last that stands at 1.
        double[] weights = [.. Enumerable.Range(0, pieceLength).Select(index => window.Weight((2.0 * index / pieceLength) - 1))];
        var densities = new double[(pieceLength / 2) + 1];
        var pieces = 0;

        for (var start = 0; start + pieceLength <= samples.Count; start += Math.Max(1, pieceLength / 2), pieces++)
        {
            var spectrum = ChirpTransform.Forward([.. weights.Select((weight, index) => new Complex(weight * samples[start + index], 0))]);

            for (var index = 0; index < densities.Length; index++)
            {
                densities[index] += (spectrum[index].Real * spectrum[index].Real) + (spectrum[index].Imaginary * spectrum[index].Imaginary);
            }
        }

        // A frequency and its negative share the power of a real signal, but 0 and half the sample rate are their own.
        var scale = 1 / (pieces * sampleRate * weights.Sum(weight => weight * weight));

        for (var index = 0; index < densities.Length; index++)
        {
            densities[index] *= index == 0 || 2 * index == pieceLength ? scale : 2 * scale;
        }

        return new([.. densities.Select((_, index) => index * sampleRate / pieceLength)], densities);
    }
}
