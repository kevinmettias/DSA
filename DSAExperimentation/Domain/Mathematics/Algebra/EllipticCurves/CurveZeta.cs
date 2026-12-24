using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

// Let N_n be the number of points of a smooth projective curve over the field with q^n elements. The series exp(Σ N_n T^n/n) is a
// fraction L(T)/((1 − T)(1 − qT)), where L has degree 2g for a curve of genus g and starts with 1. Its coefficients come in
// pairs, a_(2g−i) = q^(g−i)·a_i, so the first g counts decide it, and with it all the others. The reciprocals of its roots have
// absolute value √q, which puts N_n within 2g·√(q^n) of q^n + 1. Weil proved this for curves in 1948.
/// <summary>The zeta function of a smooth projective curve over a finite field.</summary>
public sealed class CurveZeta
{
    private readonly BigInteger[] _numerator;

    // Taking logarithms, i·a_i = Σ S_j·a_(i−j) over j from 1 to i, with S_n = N_n − q^n − 1.
    /// <summary>Finds the zeta function from as many point counts as the genus.</summary>
    /// <param name="fieldSize">The number q of elements of the field.</param>
    /// <param name="pointCounts">The number of points over the extensions of degree 1 up to the genus, those at infinity included.</param>
    /// <exception cref="ArgumentException">No smooth curve has these counts, as a coefficient would not be whole.</exception>
    public CurveZeta(BigInteger fieldSize, IReadOnlyList<BigInteger> pointCounts)
    {
        ArgumentNullException.ThrowIfNull(pointCounts);
        ArgumentOutOfRangeException.ThrowIfLessThan(fieldSize, 2);
        (FieldSize, Genus) = (fieldSize, pointCounts.Count);
        _numerator = new BigInteger[(2 * Genus) + 1];
        _numerator[0] = 1;

        for (var place = 1; place <= Genus; place++)
        {
            var sum = Enumerable.Range(1, place).Aggregate(BigInteger.Zero, (total, degree) =>
                total + ((pointCounts[degree - 1] - BigInteger.Pow(fieldSize, degree) - 1) * _numerator[place - degree]));

            if (!(sum % place).IsZero)
            {
                throw new ArgumentException("No smooth curve has these numbers of points.", nameof(pointCounts));
            }

            _numerator[place] = sum / place;
        }

        for (var place = 0; place < Genus; place++)
        {
            _numerator[(2 * Genus) - place] = BigInteger.Pow(fieldSize, Genus - place) * _numerator[place];
        }
    }

    /// <summary>The number of elements of the field.</summary>
    public BigInteger FieldSize { get; }

    /// <summary>The genus of the curve.</summary>
    public int Genus { get; }

    /// <summary>The coefficients of L from the constant 1 up to that of T^(2g).</summary>
    public IReadOnlyList<BigInteger> Numerator => _numerator;

    /// <summary>L(1), the number of points of the Jacobian of the curve, which for genus 1 is the curve itself.</summary>
    public BigInteger JacobianOrder => _numerator.Aggregate(BigInteger.Add);

    /// <summary>The number of points over an extension of the field.</summary>
    /// <param name="degree">The degree of the extension, at least 1.</param>
    /// <returns>The number of points, those at infinity included.</returns>
    public BigInteger PointCount(int degree)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(degree, 1);
        var sums = new BigInteger[degree + 1];

        for (var place = 1; place <= degree; place++)
        {
            sums[place] = place < _numerator.Length ? place * _numerator[place] : 0;

            for (var back = 1; back < place && back < _numerator.Length; back++)
            {
                sums[place] -= _numerator[back] * sums[place - back];
            }
        }

        return BigInteger.Pow(FieldSize, degree) + 1 + sums[degree];
    }

    /// <summary>Whether a point count is as close to q^n + 1 as the bound of Hasse and Weil says.</summary>
    /// <param name="degree">The degree n of the extension.</param>
    /// <returns>True when the difference is at most 2g·√(q^n), which holds in every degree for a smooth curve.</returns>
    public bool SatisfiesHasseWeilBound(int degree)
    {
        var elements = BigInteger.Pow(FieldSize, degree);
        return BigInteger.Pow(PointCount(degree) - elements - 1, 2) <= 4 * Genus * Genus * elements;
    }
}
