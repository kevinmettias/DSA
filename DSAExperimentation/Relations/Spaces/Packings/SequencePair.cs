namespace DSAExperimentation.Relations.Spaces.Packings;

/// <summary>Sequence-pair floorplan dimensions from the horizontal and vertical constraint graphs.</summary>
public static class SequencePair
{
    /// <summary>Computes the compact width and height induced by a sequence pair.</summary>
    /// <param name="widths">The block widths.</param>
    /// <param name="heights">The block heights.</param>
    /// <param name="alpha">The first permutation of block indices.</param>
    /// <param name="beta">The second permutation of block indices.</param>
    /// <returns>The floorplan width and height.</returns>
    public static (double Width, double Height) Dimensions(
        IReadOnlyList<double> widths,
        IReadOnlyList<double> heights,
        IReadOnlyList<int> alpha,
        IReadOnlyList<int> beta)
    {
        ArgumentNullException.ThrowIfNull(widths);
        ArgumentNullException.ThrowIfNull(heights);
        ArgumentNullException.ThrowIfNull(alpha);
        ArgumentNullException.ThrowIfNull(beta);
        var count = widths.Count;
        if (heights.Count != count || alpha.Count != count || beta.Count != count)
        {
            throw new ArgumentException("Every sequence and block list must have the same length.");
        }

        var alphaPosition = new int[count];
        var betaPosition = new int[count];
        for (var index = 0; index < count; index++)
        {
            alphaPosition[alpha[index]] = index;
            betaPosition[beta[index]] = index;
        }

        var horizontal = new double[count];
        var vertical = new double[count];

        for (var index = 0; index < count; index++)
        {
            horizontal[index] = widths[index];
            vertical[index] = heights[index];
        }

        for (var pass = 0; pass < count; pass++)
        {
            for (var first = 0; first < count; first++)
            {
                for (var second = 0; second < count; second++)
                {
                    if (first == second)
                    {
                        continue;
                    }

                    if (alphaPosition[first] < alphaPosition[second]
                        && betaPosition[first] < betaPosition[second])
                    {
                        horizontal[second] = Math.Max(horizontal[second], horizontal[first] + widths[second]);
                    }
                    else if (alphaPosition[first] < alphaPosition[second]
                        && betaPosition[second] < betaPosition[first])
                    {
                        vertical[second] = Math.Max(vertical[second], vertical[first] + heights[second]);
                    }
                }
            }
        }

        return (horizontal.Max(), vertical.Max());
    }
}
