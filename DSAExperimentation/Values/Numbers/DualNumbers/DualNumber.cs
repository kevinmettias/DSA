namespace DSAExperimentation.Values.Numbers.DualNumbers;

// Synthetic differential geometry takes infinitesimals as nilpotent elements of a ring: ε is not zero,
// but ε² = 0, the algebraic shadow of U4's d² = 0 chain-complex law (and the internal logic of the
// finite topos in Categories/FiniteSetTopos.cs). DualNumber is the ring R[ε]/(ε²) over some numbers R, and
// evaluating a function on a + ε computes its derivative as the infinitesimal coefficient without a limit.
//
// R is a type argument, because nothing here asks what its elements are. Over real numbers there is one infinitesimal and
// the first derivative; over dual numbers there are two, each of square 0 while their product is not, and their product
// carries the second derivative.
//
// Its laws hold up to rounding, so it claims the rounded semiring and not a ring, whose laws are exact. The size of
// a + bε is |a| + |b|, the size of a sum the sum of the two sizes, and the size of a product their product. A sum is off
// by as much as a sum in R. In a product the coefficient of ε is a sum of two products, so what one of each is off comes
// together there.
//
// Numeric domain: finite parts whose products neither overflow nor fall below about 1e-308.
/// <summary>The dual-number ring R[ε]/(ε²), where ε is a nonzero nilpotent.</summary>
/// <typeparam name="TNumber">The numbers R.</typeparam>
/// <param name="Real">The part without ε.</param>
/// <param name="Infinitesimal">The coefficient of ε.</param>
public readonly record struct DualNumber<TNumber>(TNumber Real, TNumber Infinitesimal) : ISmoothNumber<DualNumber<TNumber>>
    where TNumber : struct, ISmoothNumber<TNumber>
{
    /// <summary>The nonzero nilpotent ε.</summary>
    public static DualNumber<TNumber> Epsilon => new(TNumber.Zero, TNumber.One);

    /// <inheritdoc/>
    public static int Depth => TNumber.Depth + 1;

    /// <inheritdoc/>
    public static DualNumber<TNumber> Zero => new(TNumber.Zero, TNumber.Zero);

    /// <inheritdoc/>
    public static DualNumber<TNumber> One => new(TNumber.One, TNumber.Zero);

    /// <summary>The rounding of one sum, relative to the sum of the sizes.</summary>
    public static double AddRoundoff => TNumber.AddRoundoff;

    /// <summary>The rounding of one product, relative to the product of the sizes.</summary>
    public static double MultiplyRoundoff => TNumber.MultiplyRoundoff + TNumber.AddRoundoff;

    /// <inheritdoc/>
    public double Value => Real.Value;

    /// <summary>Reads a real number as a constant.</summary>
    /// <param name="value">The real number.</param>
    public static implicit operator DualNumber<TNumber>(double value) => new(value, TNumber.Zero);

    /// <inheritdoc/>
    public static DualNumber<TNumber> operator +(DualNumber<TNumber> left, DualNumber<TNumber> right) => Add(left, right);

    /// <inheritdoc/>
    public static DualNumber<TNumber> operator -(DualNumber<TNumber> left, DualNumber<TNumber> right) => Subtract(left, right);

    /// <inheritdoc/>
    public static DualNumber<TNumber> operator -(DualNumber<TNumber> value) => Subtract(Zero, value);

    /// <inheritdoc/>
    public static DualNumber<TNumber> operator *(DualNumber<TNumber> left, DualNumber<TNumber> right) => Multiply(left, right);

    /// <inheritdoc/>
    public static DualNumber<TNumber> operator /(DualNumber<TNumber> dividend, DualNumber<TNumber> divisor) => Divide(dividend, divisor);

    /// <inheritdoc/>
    public static DualNumber<TNumber> FromInteger(long value) => new(TNumber.FromInteger(value), TNumber.Zero);

    /// <inheritdoc/>
    public static DualNumber<TNumber> Add(DualNumber<TNumber> left, DualNumber<TNumber> right) =>
        new(left.Real + right.Real, left.Infinitesimal + right.Infinitesimal);

    /// <inheritdoc/>
    public static DualNumber<TNumber> Subtract(DualNumber<TNumber> left, DualNumber<TNumber> right) =>
        new(left.Real - right.Real, left.Infinitesimal - right.Infinitesimal);

    /// <inheritdoc/>
    public static DualNumber<TNumber> Multiply(DualNumber<TNumber> left, DualNumber<TNumber> right) =>
        new(
            left.Real * right.Real,
            (left.Real * right.Infinitesimal) + (left.Infinitesimal * right.Real));

    // The number q + rε with (q + rε)(c + dε) = a + bε has qc = a and rc + qd = b.
    /// <summary>Divides one dual number by another.</summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by. ε has no inverse, so its real part must not be 0.</param>
    /// <returns>The number whose product with the divisor is the dividend, up to rounding.</returns>
    public static DualNumber<TNumber> Divide(DualNumber<TNumber> dividend, DualNumber<TNumber> divisor)
    {
        var real = dividend.Real / divisor.Real;

        return new(real, (dividend.Infinitesimal - (real * divisor.Infinitesimal)) / divisor.Real);
    }

    // Each of the functions below is f(a + bε) = f(a) + f'(a)·bε.

    /// <inheritdoc/>
    public static DualNumber<TNumber> Sin(DualNumber<TNumber> angle) =>
        new(TNumber.Sin(angle.Real), TNumber.Cos(angle.Real) * angle.Infinitesimal);

    /// <inheritdoc/>
    public static DualNumber<TNumber> Cos(DualNumber<TNumber> angle) =>
        new(TNumber.Cos(angle.Real), -(TNumber.Sin(angle.Real) * angle.Infinitesimal));

    /// <inheritdoc/>
    public static DualNumber<TNumber> Exp(DualNumber<TNumber> value)
    {
        var power = TNumber.Exp(value.Real);

        return new(power, power * value.Infinitesimal);
    }

    /// <inheritdoc/>
    public static DualNumber<TNumber> Log(DualNumber<TNumber> value) =>
        new(TNumber.Log(value.Real), value.Infinitesimal / value.Real);

    /// <inheritdoc/>
    public static DualNumber<TNumber> Sqrt(DualNumber<TNumber> value)
    {
        var root = TNumber.Sqrt(value.Real);

        return new(root, value.Infinitesimal / (root + root));
    }

    /// <inheritdoc/>
    public static DualNumber<TNumber> Atan2(DualNumber<TNumber> y, DualNumber<TNumber> x) =>
        new(
            TNumber.Atan2(y.Real, x.Real),
            ((x.Real * y.Infinitesimal) - (y.Real * x.Infinitesimal)) / ((x.Real * x.Real) + (y.Real * y.Real)));

    /// <summary>Gives a point an infinitesimal step along one coordinate.</summary>
    /// <param name="point">The point.</param>
    /// <param name="direction">The coordinate, counted from 0.</param>
    /// <returns>The point plus ε times the unit vector of that coordinate.</returns>
    public static DualNumber<TNumber>[] Along(ReadOnlySpan<TNumber> point, int direction)
    {
        var moved = new DualNumber<TNumber>[point.Length];

        for (var coordinate = 0; coordinate < moved.Length; coordinate++)
        {
            moved[coordinate] = new(point[coordinate], coordinate == direction ? TNumber.One : TNumber.Zero);
        }

        return moved;
    }
}
