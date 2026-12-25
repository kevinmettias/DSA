namespace DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

// Kaiser (1974): of all windows of a length, close to the one with the most energy within a given width, and the
// width is a number to choose.
/// <summary>A window whose bargain between width and quiet is a number.</summary>
/// <param name="shape">0 for no window; about 5 for Hamming's bargain, about 8.6 for Blackman's.</param>
public readonly struct KaiserWindow(double shape) : IWindow
{
    /// <inheritdoc/>
    public double Weight(double place) => Bessel(shape * Math.Sqrt(Math.Max(0, 1 - (place * place)))) / Bessel(shape);

    // The modified Bessel function of order 0, by its series: each term is (x/2k)² times the last, all are positive.
    private static double Bessel(double at)
    {
        var (sum, term) = (1.0, 1.0);

        for (var index = 1; sum + term != sum; index++)
        {
            term *= at / (2 * index) * (at / (2 * index));
            sum += term;
        }

        return sum;
    }
}
