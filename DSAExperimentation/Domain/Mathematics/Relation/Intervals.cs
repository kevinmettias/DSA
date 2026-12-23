namespace DSAExperimentation.Domain.Mathematics.Relation;

// A closed real interval [Low, High], empty when Low > High, with the hull as Join and intersection as
// Meet: the interval lattice under inclusion, a witness of ILattice. Inclusion is monotone for the
// four elementary interval operations, so an interval extension that encloses a value keeps enclosing
// it through any composition; the validated root-finding that would consume this belongs to the
// numerical wing (W12), not here.
/// <summary>A closed real interval, including the empty interval, as a lattice witness.</summary>
public readonly record struct Interval : ILattice<Interval>
{
    private Interval(double low, double high)
    {
        Low = low;
        High = high;
    }

    /// <summary>The lower endpoint; greater than <see cref="High"/> exactly when the interval is empty.</summary>
    public double Low { get; }

    /// <summary>The upper endpoint; less than <see cref="Low"/> exactly when the interval is empty.</summary>
    public double High { get; }

    /// <summary>The empty interval, the bottom of the interval lattice.</summary>
    public static Interval Empty => new(double.PositiveInfinity, double.NegativeInfinity);

    /// <summary>Whether the interval contains no points.</summary>
    public bool IsEmpty => Low > High;

    /// <summary>Makes the interval with the given endpoints, or empty when low exceeds high.</summary>
    /// <param name="low">The lower endpoint.</param>
    /// <param name="high">The upper endpoint.</param>
    /// <returns>The closed interval [low, high], or empty.</returns>
    public static Interval Of(double low, double high)
    {
        if (double.IsNaN(low) || double.IsNaN(high))
        {
            throw new ArgumentException("An interval endpoint must be a number.", nameof(low));
        }

        return low > high ? Empty : new Interval(low, high);
    }

    /// <summary>The degenerate interval [value, value].</summary>
    /// <param name="value">The single point.</param>
    /// <returns>The singleton interval.</returns>
    public static Interval Singleton(double value) => Of(value, value);

    /// <summary>Whether a point lies in the interval.</summary>
    /// <param name="value">The point.</param>
    /// <returns>True when the value is between the endpoints, inclusive.</returns>
    public bool Contains(double value) => !IsEmpty && value >= Low && value <= High;

    /// <summary>Whether this interval is a subset of another.</summary>
    /// <param name="other">The candidate superset.</param>
    /// <returns>True when every point here lies in <paramref name="other"/>.</returns>
    public bool IsSubsetOf(Interval other) =>
        IsEmpty || (!other.IsEmpty && other.Low <= Low && High <= other.High);

    /// <summary>The intersection, the meet in the lattice under inclusion.</summary>
    /// <param name="left">One interval.</param>
    /// <param name="right">The other interval.</param>
    /// <returns>Their intersection, empty when disjoint.</returns>
    public static Interval Meet(Interval left, Interval right) =>
        Of(Math.Max(left.Low, right.Low), Math.Min(left.High, right.High));

    /// <summary>The hull, the join in the lattice under inclusion.</summary>
    /// <param name="left">One interval.</param>
    /// <param name="right">The other interval.</param>
    /// <returns>The smallest interval containing both.</returns>
    public static Interval Join(Interval left, Interval right)
    {
        if (left.IsEmpty)
        {
            return right;
        }

        if (right.IsEmpty)
        {
            return left;
        }

        return Of(Math.Min(left.Low, right.Low), Math.Max(left.High, right.High));
    }

    /// <summary>The interval sum [aLow + bLow, aHigh + bHigh].</summary>
    /// <param name="left">One summand interval.</param>
    /// <param name="right">The other summand interval.</param>
    /// <returns>The interval enclosing every sum of a point from each.</returns>
    public static Interval Add(Interval left, Interval right) =>
        left.IsEmpty || right.IsEmpty
            ? Empty
            : Of(left.Low + right.Low, left.High + right.High);

    /// <summary>The interval difference [aLow - bHigh, aHigh - bLow].</summary>
    /// <param name="left">The minuend interval.</param>
    /// <param name="right">The subtrahend interval.</param>
    /// <returns>The interval enclosing every difference.</returns>
    public static Interval Subtract(Interval left, Interval right) =>
        left.IsEmpty || right.IsEmpty
            ? Empty
            : Of(left.Low - right.High, left.High - right.Low);

    /// <summary>The interval product, the hull of the four endpoint products.</summary>
    /// <param name="left">One factor interval.</param>
    /// <param name="right">The other factor interval.</param>
    /// <returns>The interval enclosing every product.</returns>
    public static Interval Multiply(Interval left, Interval right)
    {
        if (left.IsEmpty || right.IsEmpty)
        {
            return Empty;
        }

        var first = left.Low * right.Low;
        var second = left.Low * right.High;
        var third = left.High * right.Low;
        var fourth = left.High * right.High;

        return Of(
            Math.Min(Math.Min(first, second), Math.Min(third, fourth)),
            Math.Max(Math.Max(first, second), Math.Max(third, fourth)));
    }

    /// <summary>Scales an interval by a real scalar, reversing the endpoints when the scalar is negative.</summary>
    /// <param name="value">The interval.</param>
    /// <param name="scalar">The real scale factor.</param>
    /// <returns>The interval enclosing every scaled point.</returns>
    public static Interval Scale(Interval value, double scalar)
    {
        if (value.IsEmpty)
        {
            return Empty;
        }

        var first = value.Low * scalar;
        var second = value.High * scalar;

        return Of(Math.Min(first, second), Math.Max(first, second));
    }
}
