namespace DSAExperimentation.Transformations.RealFunctions.Extrema;

// The peak of a function that rises and then falls lies between two places when a place between them is at least as high as
// both. One more probe on the longer side leaves a shorter such bracket, and splitting it by the golden ratio lets every
// probe serve again as the middle or as an end, so each step costs one value and leaves 0.618 of the longer side. The
// values are only compared, so negative infinity may stand for a place where the function is not defined.
//
// Near its peak a smooth function is flat: values that differ by less than their rounding look the same there, so the value is
// good to about 16 digits and the place only to about 8.
/// <summary>Finds the highest point of a function that rises and then falls, by golden-section search.</summary>
public static class GoldenSection
{
    private const int Refinements = 200;
    private const double LargestDistance = 1e150;

    private static readonly double GoldenFraction = (3 - Math.Sqrt(5)) / 2;

    /// <summary>Finds the highest point between two places.</summary>
    /// <param name="function">The function, with a single peak between the places, which may be at one of them.</param>
    /// <param name="lower">The lower place.</param>
    /// <param name="upper">The upper place, above the lower one.</param>
    /// <returns>The peak.</returns>
    public static Peak Between(Func<double, double> function, double lower, double upper)
    {
        ArgumentNullException.ThrowIfNull(function);

        if (!(lower < upper && double.IsFinite(upper - lower)))
        {
            throw new ArgumentException("The upper place must be above the lower one, and both finite.", nameof(upper));
        }

        var middle = lower + (GoldenFraction * (upper - lower));

        return Refine(function, (lower, middle, upper), function(middle));
    }

    /// <summary>Finds the highest point of a concave function on the whole line.</summary>
    /// <param name="function">The function; negative infinity marks the places where it is not defined.</param>
    /// <param name="start">A place where it is defined.</param>
    /// <returns>The peak, infinitely far and infinitely high when the function still rises at distance 1e150.</returns>
    public static Peak OfConcave(Func<double, double> function, double start = 0)
    {
        ArgumentNullException.ThrowIfNull(function);

        if (!double.IsFinite(function(start)))
        {
            throw new ArgumentException("The function must be finite where the search starts.", nameof(function));
        }

        // A concave function rises on at most one side of any place: face that side.
        var direction = function(start + 1) > function(start - 1) ? 1.0 : -1.0;
        var ahead = Ahead(distance => function(start + (direction * distance)));

        return ahead with { Place = start + (direction * ahead.Place) };
    }

    // The peak of a concave function that does not rise from 0 towards -1. Doubling the distance brackets it.
    private static Peak Ahead(Func<double, double> function)
    {
        var (low, middle, high) = (-1.0, 0.0, 1.0);
        var best = function(middle);

        for (var next = function(high); next > best; next = function(high))
        {
            if (high > LargestDistance)
            {
                return new Peak(double.PositiveInfinity, double.PositiveInfinity);
            }

            best = next;
            (low, middle, high) = (middle, high, 2 * high);
        }

        return Refine(function, (low, middle, high), best);
    }

    private static Peak Refine(Func<double, double> function, (double Low, double Middle, double High) bracket, double best)
    {
        var (low, middle, high) = bracket;

        for (var refinement = 0; refinement < Refinements; refinement++)
        {
            var probe = high - middle > middle - low
                ? middle + (GoldenFraction * (high - middle))
                : middle - (GoldenFraction * (middle - low));
            var value = function(probe);
            var isBetter = value > best;

            if (probe > middle == isBetter)
            {
                low = isBetter ? middle : probe;
            }
            else
            {
                high = isBetter ? middle : probe;
            }

            if (isBetter)
            {
                (middle, best) = (probe, value);
            }
        }

        return new Peak(middle, best);
    }
}
