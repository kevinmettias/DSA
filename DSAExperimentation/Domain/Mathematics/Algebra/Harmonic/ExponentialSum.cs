using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

// A finite sum of weighted characters of the circle R/Z, the sum of w e^(2 pi i t) over its terms. The phases t are turns
// and need not be evenly spaced, which is what a discrete Fourier transform asks of its own; a transform's value at one
// frequency is this sum with the phases k n / N.
/// <summary>A finite weighted sum of unit complex numbers given by their phases.</summary>
public static class ExponentialSum
{
    /// <summary>Adds up the weighted unit complex numbers.</summary>
    /// <param name="terms">Each term's phase in whole turns, and its weight.</param>
    /// <returns>The sum of weight times e^(2 pi i phase).</returns>
    public static Complex Of(IEnumerable<(double Turns, double Weight)> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        var sum = Complex.Zero;

        foreach (var (turns, weight) in terms)
        {
            sum += Complex.FromPolarCoordinates(1, 2 * Math.PI * turns) * weight;
        }

        return sum;
    }
}
