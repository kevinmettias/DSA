using System.Numerics;

namespace DSAExperimentation.Operations.Measures.Hypotheses;

/// <summary>The Sauer-Shelah growth bound on the number of distinct traces of a hypothesis class.</summary>
public static class SauerShelah
{
    /// <summary>The bound sum_{i=0}^{vc} C(points, i) on distinct labelings of points.</summary>
    /// <param name="points">The number of points.</param>
    /// <param name="vcDimension">The VC dimension of the class.</param>
    /// <returns>The Sauer-Shelah bound.</returns>
    /// <exception cref="OverflowException">The bound is larger than a long.</exception>
    public static long Bound(int points, int vcDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(points);
        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        var subsets = BigInteger.One;
        var total = BigInteger.One;

        // Each number of subsets comes from the one before, and a sum past the largest long only grows.
        for (var size = 1; size <= Math.Min(points, vcDimension) && total <= long.MaxValue; size++)
        {
            subsets = subsets * (points - size + 1) / size;
            total += subsets;
        }

        return (long)total;
    }
}
