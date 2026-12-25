using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Values.Numbers.DualNumbers;

// Synthetic differential geometry takes infinitesimals as nilpotent elements of a ring: ε is not zero,
// but ε² = 0, the algebraic shadow of U4's d² = 0 chain-complex law (and the internal logic of the
// finite topos in Categories/FiniteSetTopos.cs). DualNumber is the ring R[ε]/(ε²) over doubles, and
// evaluating a function on a + ε computes its derivative as the infinitesimal coefficient without a limit.
//
// Its laws hold up to rounding, so it claims the rounded semiring and not a ring, whose laws are exact. The size of
// a + bε is |a| + |b|, the size of a sum the sum of the two sizes, and the size of a product their product. A sum is off
// by at most one unit of roundoff. In a product the coefficient of ε is a sum of two products and rounds twice on the
// way, so a product is off by at most two.
//
// Numeric domain: finite parts whose products neither overflow nor fall below about 1e-308.
/// <summary>The dual-number ring R[ε]/(ε²), where ε is a nonzero nilpotent.</summary>
/// <param name="Real">The real part.</param>
/// <param name="Infinitesimal">The coefficient of ε.</param>
public readonly record struct DualNumber(double Real, double Infinitesimal) : IRoundedSemiring<DualNumber>, IArithmetic<DualNumber>
{
    // A coefficient of a product is rounded as a product and again as a sum.
    private const int ProductRoundings = 2;

    /// <summary>The nonzero nilpotent ε.</summary>
    public static DualNumber Epsilon => new(0.0, 1.0);

    /// <inheritdoc/>
    public static DualNumber Zero => default;

    /// <inheritdoc/>
    public static DualNumber One => new(1.0, 0.0);

    /// <summary>The rounding of one sum, relative to the sum of the sizes.</summary>
    public static double AddRoundoff => RoundingError.Unit<double>();

    /// <summary>The rounding of one product, relative to the product of the sizes.</summary>
    public static double MultiplyRoundoff => ProductRoundings * RoundingError.Unit<double>();

    /// <inheritdoc/>
    public static DualNumber Add(DualNumber left, DualNumber right) =>
        new(left.Real + right.Real, left.Infinitesimal + right.Infinitesimal);

    /// <inheritdoc/>
    public static DualNumber Multiply(DualNumber left, DualNumber right) =>
        new(
            left.Real * right.Real,
            (left.Real * right.Infinitesimal) + (left.Infinitesimal * right.Real));

    /// <inheritdoc/>
    public static DualNumber FromInteger(long value) => new(value, 0.0);

    /// <inheritdoc/>
    public static DualNumber Subtract(DualNumber left, DualNumber right) =>
        new(left.Real - right.Real, left.Infinitesimal - right.Infinitesimal);

    // The number q + rε with (q + rε)(c + dε) = a + bε has qc = a and rc + qd = b.
    /// <summary>Divides one dual number by another.</summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by. ε has no inverse, so its real part must not be 0.</param>
    /// <returns>The number whose product with the divisor is the dividend, up to rounding.</returns>
    public static DualNumber Divide(DualNumber dividend, DualNumber divisor)
    {
        var real = dividend.Real / divisor.Real;
        return new(real, (dividend.Infinitesimal - (real * divisor.Infinitesimal)) / divisor.Real);
    }
}
