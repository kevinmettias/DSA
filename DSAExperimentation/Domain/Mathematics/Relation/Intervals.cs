namespace DSAExperimentation.Domain.Mathematics.Relation;

// A closed real interval [Low, High], empty when Low > High, with the hull as Join and intersection as
// Meet: the interval lattice under inclusion, a witness of ILattice. Inclusion is monotone for the
// four elementary interval operations, so an interval extension that encloses a value keeps enclosing
// it through any composition; the validated root-finding that would consume this belongs to the
// numerical wing (W12), not here.
//
// The endpoints are doubles, so an operation's exact endpoint may fall between two of them. Rounding it to
// the nearest could leave the exact result outside, so a low endpoint is rounded down and a high one up. The
// rounding error itself is a double - TwoSum gives a sum's and a fused multiply-add a product's - and its
// sign says whether the nearest double is already on the safe side, so an exact result stays as it is.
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
            : Of(SumDown(left.Low, right.Low), SumUp(left.High, right.High));

    /// <summary>The interval difference [aLow - bHigh, aHigh - bLow].</summary>
    /// <param name="left">The minuend interval.</param>
    /// <param name="right">The subtrahend interval.</param>
    /// <returns>The interval enclosing every difference.</returns>
    public static Interval Subtract(Interval left, Interval right) =>
        left.IsEmpty || right.IsEmpty
            ? Empty
            : Of(SumDown(left.Low, -right.High), SumUp(left.High, -right.Low));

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

        return Of(
            Math.Min(
                Math.Min(ProductDown(left.Low, right.Low), ProductDown(left.Low, right.High)),
                Math.Min(ProductDown(left.High, right.Low), ProductDown(left.High, right.High))),
            Math.Max(
                Math.Max(ProductUp(left.Low, right.Low), ProductUp(left.Low, right.High)),
                Math.Max(ProductUp(left.High, right.Low), ProductUp(left.High, right.High))));
    }

    /// <summary>Scales an interval by a real scalar, reversing the endpoints when the scalar is negative.</summary>
    /// <param name="value">The interval.</param>
    /// <param name="scalar">The real scale factor.</param>
    /// <returns>The interval enclosing every scaled point.</returns>
    public static Interval Scale(Interval value, double scalar) => Multiply(value, Singleton(scalar));

    private static double SumDown(double left, double right) => -SumUp(-left, -right);

    // The least double at or above the exact sum. An infinite endpoint stands for no bound, so adding the two
    // opposite infinities gives no bound either.
    private static double SumUp(double left, double right)
    {
        var sum = left + right;

        if (double.IsNaN(sum))
        {
            return double.PositiveInfinity;
        }

        if (double.IsInfinity(sum))
        {
            return sum > 0 || double.IsInfinity(left) || double.IsInfinity(right) ? sum : double.MinValue;
        }

        var rightPart = sum - left;
        var error = (left - (sum - rightPart)) + (right - rightPart);

        return error <= 0 ? sum : Math.BitIncrement(sum);
    }

    private static double ProductDown(double left, double right) => -ProductUp(-left, right);

    // The least double at or above the exact product, where zero times an unbounded endpoint is zero. Below
    // 2^-969 the error of a product can be smaller than every double, so the product is stepped up without
    // asking for it, though never past zero, whose side of the product is known from the signs.
    private static double ProductUp(double left, double right)
    {
        if (left == 0 || right == 0)
        {
            return 0;
        }

        var product = left * right;

        if (double.IsInfinity(product))
        {
            return product > 0 || double.IsInfinity(left) || double.IsInfinity(right) ? product : double.MinValue;
        }

        if (Math.Abs(product) < SmallestProductWithAnExactError)
        {
            return left > 0 == right > 0 ? Math.BitIncrement(product) : Math.Min(0.0, Math.BitIncrement(product));
        }

        return Math.FusedMultiplyAdd(left, right, -product) <= 0 ? product : Math.BitIncrement(product);
    }

    private const double SmallestProductWithAnExactError = 2.004168360008973e-292;
}
