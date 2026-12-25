namespace DSAExperimentation.Transformations.RealFunctions.Interpolation;

// One polynomial of degree n goes through n + 1 points. Lagrange's formula for it, written as a mean of the
// values with weights that depend on the places alone, costs n steps for each point and does not lose digits the
// polynomial itself does not (Berrut and Trefethen, 2004; Higham, 2004). What can go wrong is the polynomial: with
// evenly spaced places it swings wildly near the ends, by 2^n, while with Chebyshev's, closer together towards the
// ends, it is almost the best one there is.
/// <summary>The polynomial through given points.</summary>
public sealed class BarycentricPolynomial
{
    private readonly double[] _places;
    private readonly double[] _values;
    private readonly double[] _weights;

    /// <summary>The highest power it can have.</summary>
    public int Degree => _places.Length - 1;

    private BarycentricPolynomial(double[] places, double[] values, double[] weights) => (_places, _values, _weights) = (places, values, weights);

    /// <summary>Goes through points at any places.</summary>
    /// <param name="places">The places, no two the same.</param>
    /// <param name="values">The value at each.</param>
    /// <returns>The polynomial.</returns>
    /// <exception cref="ArgumentException">There are no places, not as many values, or two places are the same.</exception>
    public static BarycentricPolynomial Through(IReadOnlyList<double> places, IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(places);
        ArgumentNullException.ThrowIfNull(values);

        if (places.Count == 0 || places.Count != values.Count || places.Distinct().Count() != places.Count)
        {
            throw new ArgumentException("There must be a value for each place, and no place twice.", nameof(places));
        }

        // Only the weights' ratios matter, so distances are measured in quarters of the range, which keeps the
        // products of many of them from running out of the doubles.
        var unit = places.Count == 1 ? 1 : (places.Max() - places.Min()) / 4;
        double[] weights = [.. places.Select(place => 1 / places.Where(other => other != place).Aggregate(1.0, (product, other) => product * ((place - other) / unit)))];

        return new([.. places], [.. values], weights);
    }

    /// <summary>Goes through a function's values at Chebyshev's places, where a cosine wave is highest and lowest.</summary>
    /// <param name="function">The function.</param>
    /// <param name="low">The beginning of the range.</param>
    /// <param name="high">Its end.</param>
    /// <param name="degree">The highest power, 1 or more.</param>
    /// <returns>The polynomial. For a function without corners its error falls geometrically with the degree.</returns>
    public static BarycentricPolynomial ThroughChebyshevPoints(Func<double, double> function, double low, double high, int degree)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(degree);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(low, high);
        double[] places = [.. Enumerable.Range(0, degree + 1).Select(index => low + ((high - low) * (1 - Math.Cos(Math.PI * index / degree)) / 2))];

        // There all the weights are the same but for their signs, and half as large at the ends.
        double[] weights = [.. places.Select((_, index) => (index % 2 == 0 ? 1 : -1) * (index == 0 || index == degree ? 0.5 : 1))];

        return new(places, [.. places.Select(function)], weights);
    }

    /// <summary>Reads the polynomial.</summary>
    /// <param name="at">Where.</param>
    /// <returns>Its value.</returns>
    public double Evaluate(double at)
    {
        var (above, below) = (0.0, 0.0);

        for (var index = 0; index < _places.Length; index++)
        {
            var distance = at - _places[index];

            if (distance == 0)
            {
                return _values[index];
            }

            above += _weights[index] / distance * _values[index];
            below += _weights[index] / distance;
        }

        return above / below;
    }
}
