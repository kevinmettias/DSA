namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>The Sauer-Shelah growth bound on the number of distinct traces of a hypothesis class.</summary>
public static class SauerShelah
{
    /// <summary>The bound sum_{i=0}^{vc} C(points, i) on distinct labelings of points.</summary>
    /// <param name="points">The number of points.</param>
    /// <param name="vcDimension">The VC dimension of the class.</param>
    /// <returns>The Sauer-Shelah bound.</returns>
    public static long Bound(int points, int vcDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(points);
        ArgumentOutOfRangeException.ThrowIfNegative(vcDimension);
        var limit = Math.Min(points, vcDimension);
        long total = 0;

        for (var index = 0; index <= limit; index++)
        {
            total += Choose(points, index);
        }

        return total;
    }

    private static long Choose(int n, int k)
    {
        var result = 1L;
        for (var index = 1; index <= k; index++)
        {
            result = result * (n - index + 1) / index;
        }

        return result;
    }
}
