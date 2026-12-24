using System.Numerics;

namespace DSAExperimentation.Domain.Computing.FloatingPoint;

// Every finite double is an integer times a power of two, so a list of them times one shared power of
// two is a list of integers. Ratios, signs and the roots of a polynomial with these coefficients do not
// change, and integer arithmetic on them does not round.
/// <summary>The integers that finite doubles become when all are multiplied by one power of two.</summary>
public static class CommonIntegerMultiple
{
    /// <summary>Multiplies every value by the power of two that takes its last significant bit to the ones place.</summary>
    /// <param name="values">The finite values.</param>
    /// <returns>One integer per value, all scaled by the same positive factor.</returns>
    public static BigInteger[] Of(IReadOnlyList<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var exponents = values.Select(ExponentOfLastBit).ToArray();
        var smallest = exponents.DefaultIfEmpty().Min();

        return
        [
            .. values.Select((value, index) =>
                new BigInteger(Math.ScaleB(value, -exponents[index])) << (exponents[index] - smallest)),
        ];
    }

    private static int ExponentOfLastBit(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentException("Every value must be finite.", nameof(value));
        }

        return value == 0 ? 0 : Math.ILogB(value) - Binary64.FractionBits;
    }
}
