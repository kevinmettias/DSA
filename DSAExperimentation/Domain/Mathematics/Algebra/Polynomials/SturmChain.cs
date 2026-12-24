using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Polynomials;

// The chain starts with p and q and continues with negated remainders. The sign variations it loses
// between two points count the poles of q/p between them, each as +1 when q/p jumps from -infinity to
// +infinity and -1 when it jumps the other way. With q = p' every root of p counts +1, which is Sturm's
// theorem. Remainders are scaled by positive integers only, so every sign is exact.
/// <summary>The signed remainder sequence of two integer polynomials, read at both ends of the real line.</summary>
public sealed class SturmChain
{
    private readonly BigInteger[][] _chain;

    private SturmChain(BigInteger[][] chain) => _chain = chain;

    /// <summary>The Cauchy index of q/p over the real line.</summary>
    public int CauchyIndex => VariationsAt(-1) - VariationsAt(1);

    /// <summary>A greatest common divisor of p and q, from the constant term upward.</summary>
    public IReadOnlyList<BigInteger> CommonDivisor => _chain[^1];

    /// <summary>Builds the chain of p and q.</summary>
    /// <param name="first">The coefficients of p from the constant term upward, not all zero.</param>
    /// <param name="second">The coefficients of q from the constant term upward.</param>
    /// <returns>The chain, ending with a greatest common divisor.</returns>
    public static SturmChain Of(IReadOnlyList<BigInteger> first, IReadOnlyList<BigInteger> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var previous = Primitive([.. first]);
        var current = Primitive([.. second]);

        if (previous.Length == 0)
        {
            throw new ArgumentException("The zero polynomial vanishes everywhere.", nameof(first));
        }

        var chain = new List<BigInteger[]> { previous };

        while (current.Length > 0)
        {
            chain.Add(current);
            (previous, current) = (current, NegatedRemainder(previous, current));
        }

        return new SturmChain([.. chain]);
    }

    /// <summary>Counts the real roots of a polynomial, each once whatever its multiplicity.</summary>
    /// <param name="coefficients">The coefficients from the constant term upward, not all zero.</param>
    /// <returns>The number of distinct real roots.</returns>
    public static int DistinctRealRoots(IReadOnlyList<BigInteger> coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        var derivative = coefficients.Skip(1).Select((coefficient, index) => coefficient * (index + 1)).ToArray();
        return Of(coefficients, derivative).CauchyIndex;
    }

    private int VariationsAt(int end)
    {
        var variations = 0;
        var previous = 0;

        foreach (var polynomial in _chain)
        {
            var degree = polynomial.Length - 1;
            var sign = end < 0 && int.IsOddInteger(degree) ? -polynomial[^1].Sign : polynomial[^1].Sign;
            variations += sign * previous < 0 ? 1 : 0;
            previous = sign;
        }

        return variations;
    }

    // Each step multiplies by the size of the divisor's leading coefficient instead of dividing by it.
    private static BigInteger[] NegatedRemainder(BigInteger[] dividend, BigInteger[] divisor)
    {
        var remainder = (BigInteger[])dividend.Clone();
        var size = BigInteger.Abs(divisor[^1]);

        for (var power = dividend.Length - 1; power >= divisor.Length - 1; power--)
        {
            var factor = remainder[power] * divisor[^1].Sign;
            var shift = power - divisor.Length + 1;

            for (var index = 0; index <= power; index++)
            {
                remainder[index] *= size;
            }

            for (var index = 0; index < divisor.Length; index++)
            {
                remainder[shift + index] -= factor * divisor[index];
            }
        }

        return Primitive(Array.ConvertAll(remainder, BigInteger.Negate));
    }

    private static BigInteger[] Primitive(BigInteger[] coefficients)
    {
        var degree = Array.FindLastIndex(coefficients, coefficient => !coefficient.IsZero);
        var content = coefficients.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);
        return [.. coefficients.Take(degree + 1).Select(coefficient => coefficient / content)];
    }
}
