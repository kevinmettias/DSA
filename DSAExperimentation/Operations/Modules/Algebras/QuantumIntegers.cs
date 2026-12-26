namespace DSAExperimentation.Operations.Modules.Algebras;

// Both are polynomials in q with nonnegative integer coefficients, and are evaluated as such. The familiar quotients by
// q - 1 and by products of q^i - 1 are 0 over 0 at the roots of unity and lose their digits near them.
/// <summary>Finite q-integers and Gaussian binomial coefficients.</summary>
public static class QuantumIntegers
{
    /// <summary>Computes [n]_q = 1 + q + ... + q^(n-1).</summary>
    /// <param name="n">The nonnegative integer n.</param>
    /// <param name="q">The deformation parameter.</param>
    /// <returns>The q-integer.</returns>
    public static double Of(int n, double q)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(n);

        var sum = 0.0;

        for (var term = 0; term < n; term++)
        {
            sum = sum * q + 1.0;
        }

        return sum;
    }

    /// <summary>Computes the Gaussian binomial coefficient [n choose k]_q.</summary>
    /// <param name="n">The top integer.</param>
    /// <param name="k">The bottom integer.</param>
    /// <param name="q">The deformation parameter.</param>
    /// <returns>The q-binomial coefficient.</returns>
    public static double GaussianBinomial(int n, int k, double q)
    {
        if (n < 0 || k < 0 || k > n)
        {
            return 0.0;
        }

        k = Math.Min(k, n - k);

        // Pascal's rule for q: [m, j] = [m - 1, j - 1] + q^j [m - 1, j].
        var powers = new double[k + 1];
        var row = new double[k + 1];
        powers[0] = row[0] = 1.0;

        for (var index = 1; index <= k; index++)
        {
            powers[index] = powers[index - 1] * q;
        }

        for (var total = 1; total <= n; total++)
        {
            for (var chosen = Math.Min(total, k); chosen > 0; chosen--)
            {
                row[chosen] = row[chosen - 1] + powers[chosen] * row[chosen];
            }
        }

        return row[k];
    }
}
