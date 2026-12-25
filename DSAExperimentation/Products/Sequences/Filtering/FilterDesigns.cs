using DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

namespace DSAExperimentation.Products.Sequences.Filtering;

// Two ways to let low frequencies through and stop high ones. The ideal filter is a sum over all samples, past and
// future, with the weights of a sinc; cut off by a window it is finite, delays every frequency by the same half of its
// length, and its edge is as sharp as the window is long. Butterworth's (1930) is the recursion that is flattest where
// it lets through. It comes from an analog filter by a map that bends the frequencies, and is bent beforehand so
// that the edge lands where it was asked for.
/// <summary>Filters that let one side of a frequency through.</summary>
public static class FilterDesigns
{
    /// <summary>Designs a filter without recursion that lets low frequencies through.</summary>
    /// <typeparam name="TWindow">The window.</typeparam>
    /// <param name="edge">The frequency where half of a wave's height is left, as a part of the sample rate, below a half.</param>
    /// <param name="length">How many samples it mixes, an odd number.</param>
    /// <param name="window">Cuts off the ideal filter.</param>
    /// <returns>The filter, which leaves a constant as it is.</returns>
    public static RecursiveFilter LowPass<TWindow>(double edge, int length, TWindow window)
        where TWindow : struct, IWindow =>
        new(LowPassWeights(edge, length, window), [1]);

    /// <summary>Designs a filter without recursion that lets high frequencies through.</summary>
    /// <typeparam name="TWindow">The window.</typeparam>
    /// <param name="edge">The frequency where half of a wave's height is left, as a part of the sample rate, below a half.</param>
    /// <param name="length">How many samples it mixes, an odd number.</param>
    /// <param name="window">Cuts off the ideal filter.</param>
    /// <returns>The filter, which makes 0 of a constant.</returns>
    public static RecursiveFilter HighPass<TWindow>(double edge, int length, TWindow window)
        where TWindow : struct, IWindow =>
        new([.. LowPassWeights(edge, length, window).Select((weight, index) => (2 * index) + 1 == length ? 1 - weight : -weight)], [1]);

    /// <summary>Designs Butterworth's filter that lets low frequencies through.</summary>
    /// <param name="edge">The frequency where half of a wave's power is left, as a part of the sample rate, below a half.</param>
    /// <param name="order">How steeply it falls beyond: 6 dB an octave for each.</param>
    /// <returns>The filter.</returns>
    public static FilterCascade ButterworthLowPass(double edge, int order)
    {
        var bent = Bent(edge);

        return Butterworth(order, damping =>
        {
            var square = bent * bent;
            return new([square, 2 * square, square], [1 + (damping * bent) + square, 2 * (square - 1), 1 - (damping * bent) + square]);
        }, new([bent, bent], [bent + 1, bent - 1]));
    }

    /// <summary>Designs Butterworth's filter that lets high frequencies through.</summary>
    /// <param name="edge">The frequency where half of a wave's power is left, as a part of the sample rate, below a half.</param>
    /// <param name="order">How steeply it falls below: 6 dB an octave for each.</param>
    /// <returns>The filter.</returns>
    public static FilterCascade ButterworthHighPass(double edge, int order)
    {
        var bent = Bent(edge);

        return Butterworth(order, damping =>
        {
            var square = bent * bent;
            return new([1, -2, 1], [1 + (damping * bent) + square, 2 * (square - 1), 1 - (damping * bent) + square]);
        }, new([1, -1], [bent + 1, bent - 1]));
    }

    // The poles lie evenly on a half circle: in pairs, each with its damping, and for an odd order one on the axis.
    private static FilterCascade Butterworth(int order, Func<double, RecursiveFilter> pairOf, RecursiveFilter single)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(order);
        var pairs = Enumerable.Range(0, order / 2).Select(index => pairOf(2 * Math.Sin(Math.PI * ((2 * index) + 1) / (2 * order))));

        return new([.. pairs, .. order % 2 == 1 ? [single] : Array.Empty<RecursiveFilter>()]);
    }

    private static double[] LowPassWeights<TWindow>(double edge, int length, TWindow window)
        where TWindow : struct, IWindow
    {
        RequireEdge(edge);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);

        if (length % 2 == 0)
        {
            throw new ArgumentException("The length must be odd, so that there is a sample in the middle.", nameof(length));
        }

        var half = length / 2;
        double[] weights =
        [
            .. Enumerable.Range(-half, length).Select(index =>
                window.Weight(half == 0 ? 0 : (double)index / half) * (index == 0 ? 2 * edge : Math.Sin(2 * Math.PI * edge * index) / (Math.PI * index))),
        ];
        var sum = weights.Sum();

        return [.. weights.Select(weight => weight / sum)];
    }

    private static double Bent(double edge)
    {
        RequireEdge(edge);

        return Math.Tan(Math.PI * edge);
    }

    private static void RequireEdge(double edge)
    {
        if (!(edge > 0 && edge < 0.5))
        {
            throw new ArgumentOutOfRangeException(nameof(edge), "The edge lies between 0 and half the sample rate.");
        }
    }
}
