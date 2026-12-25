using System.Numerics;

namespace DSAExperimentation.Values.Numbers.Integers.Binomials;

// One row of Pascal's triangle, exactly, however far down: C(n, 0) through C(n, n) as big integers,
// each from the one before by C(n, k + 1) = C(n, k) (n - k) / (k + 1). The division is exact, since
// C(n, k) (n - k) is (k + 1) C(n, k + 1), so no remainder is ever dropped. PascalTriangle keeps every
// row to 66, where its longs run out; this is the rolling row its comment names for a caller needing
// one large row, such as the ways to place 99 mines among 400 cells.
//
// Complexity law: O(n) multiplications and divisions of numbers up to C(n, n / 2)'s n bits.
/// <summary>One row of Pascal's triangle as exact big integers, for rows past what a long holds.</summary>
public static class BinomialRow
{
    /// <summary>Computes C(n, k) for every k from 0 to n.</summary>
    /// <param name="totalCount">The row, n.</param>
    /// <returns>A new array of n + 1 coefficients, C(n, k) at index k.</returns>
    public static BigInteger[] Exact(int totalCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(totalCount);

        var row = new BigInteger[totalCount + 1];
        row[0] = BigInteger.One;

        for (var chosen = 0; chosen < totalCount; chosen++)
        {
            row[chosen + 1] = row[chosen] * (totalCount - chosen) / (chosen + 1);
        }

        return row;
    }
}
