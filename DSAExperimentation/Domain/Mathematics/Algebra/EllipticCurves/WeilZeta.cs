using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

// A curve of genus 1 has one number to its zeta function: the trace t = p + 1 − #E(F_p) of the Frobenius map, whose eigenvalues
// are the two roots of x² − tx + p. The points over larger fields follow from it as for any curve.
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

    /// <summary>Computes #E(F_{p^n}) from the zeta function of the curve.</summary>
    /// <param name="curve">The elliptic curve over F_p.</param>
    /// <param name="degree">The extension degree n ≥ 1.</param>
    /// <returns>The number of F_{p^n}-points including infinity.</returns>
    public static BigInteger PointCountOverExtension(EllipticCurve curve, int degree) =>
        new CurveZeta(curve.P, [curve.Order()]).PointCount(degree);

    /// <summary>The Frobenius power sums s_n = α^n + β^n for n = 0 through maxDegree.</summary>
    /// <param name="curve">The elliptic curve.</param>
    /// <param name="maxDegree">The largest extension degree.</param>
    /// <returns>The power sums [s_0, s_1, ..., s_maxDegree].</returns>
    public static BigInteger[] FrobeniusPowerSums(EllipticCurve curve, int maxDegree)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDegree);
        var zeta = new CurveZeta(curve.P, [curve.Order()]);
        return [.. Enumerable.Range(0, maxDegree + 1).Select(degree => degree == 0 ? 2 : BigInteger.Pow(curve.P, degree) + 1 - zeta.PointCount(degree))];
    }
}
