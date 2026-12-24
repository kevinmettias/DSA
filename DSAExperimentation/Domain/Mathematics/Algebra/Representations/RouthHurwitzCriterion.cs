using System.Numerics;
using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

// Stability is a question of signs, and a computed root near the imaginary axis has a sign that is
// rounding noise. Every finite double is an integer times a power of two, so the Routh array is built
// here in integers and its signs are exact for the coefficients given.
/// <summary>The Routh-Hurwitz criterion: which polynomials have every root in the open left half-plane.</summary>
public static class RouthHurwitzCriterion
{
    /// <summary>Decides whether every root of a real polynomial has a negative real part.</summary>
    /// <param name="coefficients">Finite coefficients from the constant term upward, not all zero.</param>
    /// <returns>True when all roots lie in the open left half-plane; a nonzero constant has none.</returns>
    public static bool HasOnlyLeftHalfPlaneRoots(IReadOnlyList<double> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        var exact = IntegerMultiple(coefficients);
        var degree = Array.FindLastIndex(exact, coefficient => !coefficient.IsZero);

        if (degree < 0)
        {
            throw new ArgumentException("The zero polynomial vanishes everywhere.", nameof(coefficients));
        }

        // The roots do not change when the leading coefficient is made positive; the criterion then asks
        // for a first column that is positive throughout.
        var sign = exact[degree].Sign;
        var upper = EverySecond(exact, degree, sign);
        var lower = EverySecond(exact, degree - 1, sign);

        for (var row = 0; row < degree; row++)
        {
            if (lower[0].Sign <= 0)
            {
                return false;
            }

            (upper, lower) = (lower, NextRow(upper, lower));
        }

        return true;
    }

    private static BigInteger[] EverySecond(BigInteger[] coefficients, int from, int sign)
    {
        var row = new List<BigInteger>();

        for (var power = from; power >= 0; power -= 2)
        {
            row.Add(sign * coefficients[power]);
        }

        return [.. row];
    }

    // The textbook row divides by lower[0]. That entry is positive here, so leaving the division out,
    // and dividing by the row's greatest common divisor to hold the size down, keeps every sign.
    private static BigInteger[] NextRow(BigInteger[] upper, BigInteger[] lower)
    {
        var row = new BigInteger[upper.Length - 1];
        var divisor = BigInteger.Zero;

        for (var column = 0; column < row.Length; column++)
        {
            var beyond = column + 1 < lower.Length ? lower[column + 1] : BigInteger.Zero;
            row[column] = (lower[0] * upper[column + 1]) - (upper[0] * beyond);
            divisor = BigInteger.GreatestCommonDivisor(divisor, row[column]);
        }

        return divisor.IsZero ? row : Array.ConvertAll(row, entry => entry / divisor);
    }

    private static BigInteger[] IntegerMultiple(IReadOnlyList<double> coefficients)
    {
        var exponents = coefficients.Select(ExponentOfLastBit).ToArray();
        var smallest = exponents.DefaultIfEmpty().Min();

        return
        [
            .. coefficients.Select((coefficient, index) =>
                new BigInteger(Math.ScaleB(coefficient, -exponents[index])) << (exponents[index] - smallest)),
        ];
    }

    private static int ExponentOfLastBit(double coefficient)
    {
        if (!double.IsFinite(coefficient))
        {
            throw new ArgumentException("Every coefficient must be finite.", nameof(coefficient));
        }

        return coefficient == 0 ? 0 : Math.ILogB(coefficient) - Binary64.FractionBits;
    }
}
