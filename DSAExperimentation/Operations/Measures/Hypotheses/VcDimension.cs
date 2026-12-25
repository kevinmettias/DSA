namespace DSAExperimentation.Operations.Measures.Hypotheses;

/// <summary>The Vapnik-Chervonenkis dimension of a finite hypothesis class over a finite domain.</summary>
public static class VcDimension
{
    /// <summary>Computes the largest shattered subset of the domain.</summary>
    /// <param name="hypotheses">Each hypothesis as a bitmask over the domain points.</param>
    /// <param name="pointCount">The number of domain points, at most 20.</param>
    /// <returns>The VC dimension.</returns>
    public static int Of(IReadOnlyList<ulong> hypotheses, int pointCount)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        ArgumentOutOfRangeException.ThrowIfNegative(pointCount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(pointCount, 20);

        var dimension = 0;
        var subsets = 1 << pointCount;

        for (var mask = 0; mask < subsets; mask++)
        {
            var size = System.Numerics.BitOperations.PopCount((uint)mask);
            if (size <= dimension)
            {
                continue;
            }

            if (Shatters(hypotheses, pointCount, mask, size))
            {
                dimension = size;
            }
        }

        return dimension;
    }

    private static bool Shatters(IReadOnlyList<ulong> hypotheses, int pointCount, int subsetMask, int size)
    {
        var seen = new bool[1 << size];

        foreach (var hypothesis in hypotheses)
        {
            var projected = 0;
            var bit = 0;

            for (var point = 0; point < pointCount; point++)
            {
                if ((subsetMask & (1 << point)) == 0)
                {
                    continue;
                }

                if ((hypothesis & (1UL << point)) != 0)
                {
                    projected |= 1 << bit;
                }

                bit++;
            }

            seen[projected] = true;
        }

        return seen.All(value => value);
    }
}
