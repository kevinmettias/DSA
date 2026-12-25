namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

// Between two points with a slope at each there is one cubic (Hermite). So a curve of cubics that joins
// without corners is its points and their slopes, and the kinds of spline differ in how the slopes are chosen.
/// <summary>A curve through given points, a cubic between each two and without corners.</summary>
public sealed class PiecewiseCubic
{
    private readonly double[] _places;
    private readonly double[] _values;
    private readonly double[] _slopes;

    /// <summary>Where the curve begins; before it the first cubic goes on.</summary>
    public double Low => _places[0];

    /// <summary>Where the curve ends; after it the last cubic goes on.</summary>
    public double High => _places[^1];

    /// <summary>Joins cubics from points and slopes.</summary>
    /// <param name="places">The places, two or more, each after the one before.</param>
    /// <param name="values">The value at each.</param>
    /// <param name="slopes">The slope at each.</param>
    /// <exception cref="ArgumentException">There are fewer than two places, they are not in order, or the lengths differ.</exception>
    public PiecewiseCubic(IReadOnlyList<double> places, IReadOnlyList<double> values, IReadOnlyList<double> slopes)
    {
        ArgumentNullException.ThrowIfNull(slopes);
        RequirePoints(places, values);
        ArgumentOutOfRangeException.ThrowIfNotEqual(slopes.Count, places.Count, nameof(slopes));
        (_places, _values, _slopes) = ([.. places], [.. values], [.. slopes]);
    }

    /// <summary>Joins cubics through points, the slopes chosen by a rule.</summary>
    /// <typeparam name="TSlopes">The rule.</typeparam>
    /// <param name="places">The places, two or more, each after the one before.</param>
    /// <param name="values">The value at each.</param>
    /// <param name="rule">Chooses the slopes.</param>
    /// <returns>The curve.</returns>
    /// <exception cref="ArgumentException">There are fewer than two places, they are not in order, or the lengths differ.</exception>
    public static PiecewiseCubic Through<TSlopes>(IReadOnlyList<double> places, IReadOnlyList<double> values, TSlopes rule)
        where TSlopes : struct, ISlopeRule
    {
        RequirePoints(places, values);

        return new(places, values, rule.Choose([.. places], [.. values]));
    }

    /// <summary>Reads the curve.</summary>
    /// <param name="at">Where.</param>
    /// <returns>Its value.</returns>
    public double Evaluate(double at)
    {
        var (piece, along) = Locate(at);
        var (_, second, third) = CoefficientsOf(piece);

        return _values[piece] + (along * (_slopes[piece] + (along * (second + (along * third)))));
    }

    /// <summary>Reads how steep the curve is.</summary>
    /// <param name="at">Where.</param>
    /// <returns>Its slope.</returns>
    public double Slope(double at)
    {
        var (piece, along) = Locate(at);
        var (_, second, third) = CoefficientsOf(piece);

        return _slopes[piece] + (along * ((2 * second) + (3 * along * third)));
    }

    /// <summary>Integrates the curve.</summary>
    /// <param name="from">Where to begin.</param>
    /// <param name="to">Where to end; before the beginning, the integral changes its sign.</param>
    /// <returns>The integral, exact but for rounding.</returns>
    public double Integral(double from, double to)
    {
        var (first, start) = Locate(from);
        var (last, end) = Locate(to);
        var sum = AreaOf(last, end) - AreaOf(first, start);

        for (var piece = Math.Min(first, last); piece < Math.Max(first, last); piece++)
        {
            sum += Math.Sign(last - first) * AreaOf(piece, _places[piece + 1] - _places[piece]);
        }

        return sum;
    }

    private static void RequirePoints(IReadOnlyList<double> places, IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(places);
        ArgumentNullException.ThrowIfNull(values);

        if (places.Count < 2 || places.Count != values.Count || !places.Skip(1).Zip(places, (next, place) => next > place).All(isAfter => isAfter))
        {
            throw new ArgumentException("There must be two places or more, each after the one before, with a value each.", nameof(places));
        }
    }

    private double AreaOf(int piece, double along)
    {
        var (_, second, third) = CoefficientsOf(piece);

        return along * (_values[piece] + (along * ((_slopes[piece] / 2) + (along * ((second / 3) + (along * third / 4))))));
    }

    private (int Piece, double Along) Locate(double at)
    {
        var found = Array.BinarySearch(_places, at);
        var piece = Math.Clamp(found >= 0 ? found : ~found - 1, 0, _places.Length - 2);

        return (piece, at - _places[piece]);
    }

    private (double Chord, double Second, double Third) CoefficientsOf(int piece)
    {
        var width = _places[piece + 1] - _places[piece];
        var chord = (_values[piece + 1] - _values[piece]) / width;

        return (chord, ((3 * chord) - (2 * _slopes[piece]) - _slopes[piece + 1]) / width, (_slopes[piece] + _slopes[piece + 1] - (2 * chord)) / width / width);
    }
}
