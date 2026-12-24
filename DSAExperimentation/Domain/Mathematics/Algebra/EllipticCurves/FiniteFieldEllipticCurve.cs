using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;

/// <summary>A point on an elliptic curve over F_p, or the point at infinity.</summary>
/// <param name="IsInfinity">Whether this is the identity point at infinity.</param>
/// <param name="X">The affine x-coordinate.</param>
/// <param name="Y">The affine y-coordinate.</param>
public readonly record struct EllipticPoint(bool IsInfinity, int X, int Y)
{
    /// <summary>The point at infinity, the group identity.</summary>
    public static EllipticPoint Infinity => new(true, 0, 0);

    /// <summary>Builds an affine point.</summary>
    /// <param name="x">The x-coordinate.</param>
    /// <param name="y">The y-coordinate.</param>
    /// <returns>The affine point.</returns>
    public static EllipticPoint Finite(int x, int y) => new(false, x, y);
}

// The finite-field elliptic curve y² = x³ + a x + b over F_p with p prime, nonsingular
// (4a³ + 27b² ≠ 0 mod p). Point addition uses the chord/tangent formulas with modular inverses,
// and scalar multiplication is double-and-add; the group laws and Hasse's point-count bound are
// checked on small fields. A residue has up to 31 bits, so a product of two fits a long and a product of
// three does not: every product is reduced before the next. No curve stands out as the usual one, so the default value of
// the type has no field, and says so when it is used.
/// <summary>An elliptic curve over the prime field F_p with its point group operations.</summary>
public readonly struct EllipticCurve
{
    private readonly int _prime;

    /// <summary>Builds the curve y² = x³ + a x + b over F_p.</summary>
    /// <param name="prime">The prime field modulus.</param>
    /// <param name="a">The x coefficient modulo p.</param>
    /// <param name="b">The constant coefficient modulo p.</param>
    public EllipticCurve(int prime, int a, int b)
    {
        if (prime < 3 || !Primality.IsPrime(prime))
        {
            throw new ArgumentOutOfRangeException(nameof(prime));
        }

        _prime = prime;
        A = (int)Mod(a, prime);
        B = (int)Mod(b, prime);
        var cube = Mod(Mod((long)A * A, prime) * A, prime);
        var discriminant = Mod(4 * cube + 27 * Mod((long)B * B, prime), prime);

        if (discriminant == 0)
        {
            throw new ArgumentException("The curve is singular.");
        }
    }

    /// <summary>The prime field modulus p.</summary>
    /// <exception cref="InvalidOperationException">This is the type's default value, which is no curve.</exception>
    public int P => _prime != 0
        ? _prime
        : throw new InvalidOperationException("This is no curve yet: give the constructor a prime and two coefficients.");

    /// <summary>The curve coefficient a modulo p.</summary>
    public int A { get; }

    /// <summary>The curve coefficient b modulo p.</summary>
    public int B { get; }

    /// <summary>Says whether a point lies on the curve (infinity always does).</summary>
    /// <param name="point">The point.</param>
    /// <returns>True when the curve equation holds modulo p.</returns>
    public bool IsOnCurve(EllipticPoint point)
    {
        if (point.IsInfinity)
        {
            return true;
        }

        return Mod((long)point.Y * point.Y, P) == RightSide(point.X);
    }

    /// <summary>The group inverse -P: reflect the y-coordinate.</summary>
    /// <param name="point">The point.</param>
    /// <returns>The inverse point.</returns>
    public EllipticPoint Negate(EllipticPoint point) =>
        point.IsInfinity ? EllipticPoint.Infinity : EllipticPoint.Finite(point.X, (int)Mod(-point.Y, P));

    /// <summary>Adds two curve points using the chord/tangent group law.</summary>
    /// <param name="left">The first point.</param>
    /// <param name="right">The second point.</param>
    /// <returns>Their sum.</returns>
    public EllipticPoint Add(EllipticPoint left, EllipticPoint right)
    {
        if (left.IsInfinity)
        {
            return right;
        }

        if (right.IsInfinity)
        {
            return left;
        }

        long slope;

        if (left.X == right.X)
        {
            if (Mod((long)left.Y + right.Y, P) == 0)
            {
                return EllipticPoint.Infinity;
            }

            var numerator = Mod(3 * Mod((long)left.X * left.X, P) + A, P);
            slope = Mod(numerator * Inverse(2L * left.Y, P), P);
        }
        else
        {
            var numerator = Mod((long)right.Y - left.Y, P);
            slope = Mod(numerator * Inverse((long)right.X - left.X, P), P);
        }

        var x = Mod(slope * slope - left.X - right.X, P);
        var y = Mod(slope * (left.X - x) - left.Y, P);
        return EllipticPoint.Finite((int)x, (int)y);
    }

    /// <summary>Multiplies a point by a nonnegative scalar using double-and-add.</summary>
    /// <param name="point">The base point.</param>
    /// <param name="scalar">The nonnegative scalar.</param>
    /// <returns>scalar * point.</returns>
    public EllipticPoint Multiply(EllipticPoint point, int scalar)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(scalar);
        var result = EllipticPoint.Infinity;
        var addend = point;

        while (scalar > 0)
        {
            if ((scalar & 1) != 0)
            {
                result = Add(result, addend);
            }

            addend = Add(addend, addend);
            scalar >>= 1;
        }

        return result;
    }

    /// <summary>Enumerates all affine points on the curve, followed by the point at infinity.</summary>
    /// <returns>The whole point group.</returns>
    public IReadOnlyList<EllipticPoint> Points()
    {
        var points = new List<EllipticPoint>();

        for (var x = 0; x < P; x++)
        {
            var right = RightSide(x);

            for (var y = 0; y < P; y++)
            {
                if (Mod((long)y * y, P) == right)
                {
                    points.Add(EllipticPoint.Finite(x, y));
                }
            }
        }

        points.Add(EllipticPoint.Infinity);
        return points;
    }

    /// <summary>The number of points on the curve including infinity.</summary>
    /// <returns>The group order.</returns>
    public int Order() => Points().Count;

    // x³ + a x + b as (x² + a) x + b.
    private long RightSide(int x) => Mod(Mod((long)x * x + A, P) * x + B, P);

    private static long Mod(long value, int modulus)
    {
        var remainder = value % modulus;
        return remainder < 0 ? remainder + modulus : remainder;
    }

    private static long Inverse(long value, int modulus)
    {
        var (oldR, r) = (Mod(value, modulus), (long)modulus);
        var (oldS, s) = (1L, 0L);

        while (r != 0)
        {
            var quotient = oldR / r;
            (oldR, r) = (r, oldR - quotient * r);
            (oldS, s) = (s, oldS - quotient * s);
        }

        if (oldR != 1)
        {
            throw new InvalidOperationException("The value is not invertible modulo p.");
        }

        return Mod(oldS, modulus);
    }
}
