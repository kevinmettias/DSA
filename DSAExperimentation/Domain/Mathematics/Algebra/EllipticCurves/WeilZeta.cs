using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

// The Hasse-Weil zeta shadow of an elliptic curve over F_p: the Frobenius trace t = p + 1 - #E(F_p),
// the Hasse bound |t| ≤ 2√p, and extension point counts N_n = p^n + 1 - (α^n + β^n) via the
// Newton recurrence s_n = t s_{n-1} - p s_{n-2}. Rationality, the functional equation and the
// Riemann hypothesis for the zeta function are recorded as documented laws.
/// <summary>Frobenius trace, Hasse bound and extension point counts for an elliptic curve over F_p.</summary>
public static class EllipticCurveZeta
{
    /// <summary>The Frobenius trace p + 1 - #E(F_p).</summary>
    /// <param name="curve">The elliptic curve over F_p.</param>
    /// <returns>The trace of Frobenius.</returns>
    public static int FrobeniusTrace(EllipticCurve curve) => curve.P + 1 - curve.Order();

    /// <summary>Checks the Hasse bound |t| ≤ 2√p.</summary>
    /// <param name="curve">The elliptic curve.</param>
    /// <returns>True when the trace lies in the Hasse interval.</returns>
    public static bool SatisfiesHasseBound(EllipticCurve curve) =>
        Math.Abs(FrobeniusTrace(curve)) <= (2.0 * Math.Sqrt(curve.P)) + 1e-9;

    /// <summary>Computes #E(F_{p^n}) via the Frobenius power-sum recurrence.</summary>
    /// <param name="curve">The elliptic curve over F_p.</param>
    /// <param name="degree">The extension degree n ≥ 1.</param>
    /// <returns>The number of F_{p^n}-points including infinity.</returns>
    public static BigInteger PointCountOverExtension(EllipticCurve curve, int degree)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        var trace = FrobeniusTrace(curve);
        var powerSum = (long)trace;

        if (degree >= 2)
        {
            var previousPrevious = 2L;
            var previous = (long)trace;

            for (var step = 2; step <= degree; step++)
            {
                var current = ((long)trace * previous) - ((long)curve.P * previousPrevious);
                previousPrevious = previous;
                previous = current;
            }

            powerSum = previous;
        }

        return BigInteger.Pow(curve.P, degree) + 1 - powerSum;
    }

    /// <summary>The Frobenius power sums s_n = α^n + β^n for n = 0 through maxDegree.</summary>
    /// <param name="curve">The elliptic curve.</param>
    /// <param name="maxDegree">The largest extension degree.</param>
    /// <returns>The power sums [s_0, s_1, ..., s_maxDegree].</returns>
    public static BigInteger[] FrobeniusPowerSums(EllipticCurve curve, int maxDegree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDegree);
        var sums = new BigInteger[maxDegree + 1];

        if (maxDegree >= 0)
        {
            sums[0] = 2;
        }

        if (maxDegree >= 1)
        {
            sums[1] = FrobeniusTrace(curve);
        }

        for (var degree = 2; degree <= maxDegree; degree++)
        {
            sums[degree] = (FrobeniusTrace(curve) * sums[degree - 1]) - (curve.P * sums[degree - 2]);
        }

        return sums;
    }
}

/// <summary>Documented Weil conjectures for curves over finite fields.</summary>
public static class WeilTheorems
{
    /// <summary>Rationality: Z(E/F_p, T) = P(T)/((1-T)(1-pT)) with P quadratic.</summary>
    public const string Rationality = "The zeta function of a curve over F_q is a rational function with a quadratic numerator.";

    /// <summary>The functional equation pairs T with 1/(qT).</summary>
    public const string FunctionalEquation = "The zeta numerator satisfies the functional equation with roots closed under q/T.";

    /// <summary>The Riemann hypothesis places all numerator roots on |T| = q^(-1/2).</summary>
    public const string RiemannHypothesis = "All Frobenius eigenvalues have absolute value sqrt(q).";
}
