using DSAExperimentation.Relations.Spaces.Forms;

namespace DSAExperimentation.Operations.Measures.Estimation;

// The Fisher information measures how far a small change of the chances can be told from none. With the square roots of the
// chances as coordinates, a law is a point of the unit sphere, and that measure is twice the usual length on it. So the shortest
// way from one law to another runs along a great circle.
/// <summary>The distance between laws on the same outcomes, whose small steps are measured by the Fisher information.</summary>
public static class FisherRaoMetric
{
    /// <summary>The square of the length of a small change of the chances.</summary>
    /// <param name="chances">The chance of each outcome.</param>
    /// <param name="change">How the chance of each outcome changes; the changes add up to 0.</param>
    /// <returns>The Fisher information in that direction, endless when an outcome without a chance gains one.</returns>
    public static double SquaredLength(IReadOnlyList<double> chances, IReadOnlyList<double> change)
    {
        FiniteLaw.Require(chances, nameof(chances));
        ArgumentNullException.ThrowIfNull(change);

        return chances.Zip(change, (chance, step) => step == 0 ? 0 : step * step / chance).Sum();
    }

    // Two unit vectors at an angle a are 2 sin(a/2) apart. For laws close to one another this keeps the digits that the arc
    // cosine of a product near 1 would lose.
    /// <summary>The length of the shortest way between two laws.</summary>
    /// <param name="first">The chances under one law.</param>
    /// <param name="second">The chances under the other.</param>
    /// <returns>The distance, from 0 to π, which is reached when no outcome has a chance under both.</returns>
    public static double Distance(IReadOnlyList<double> first, IReadOnlyList<double> second)
    {
        FiniteLaw.Require(first, nameof(first));
        FiniteLaw.Require(second, nameof(second));

        return 4 * Math.Asin(Math.Min(1, EuclideanInnerProduct.L2Norm([.. first.Zip(second, (left, right) => Math.Sqrt(left) - Math.Sqrt(right))]) / 2));
    }

    /// <summary>A law on the shortest way between two others.</summary>
    /// <param name="first">The law at the start.</param>
    /// <param name="second">The law at the end.</param>
    /// <param name="share">How much of the way is behind it, from 0 to 1.</param>
    /// <returns>The chances under that law.</returns>
    public static double[] Between(IReadOnlyList<double> first, IReadOnlyList<double> second, double share)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(share);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(share, 1);
        var angle = Distance(first, second) / 2;

        if (angle == 0)
        {
            return [.. first];
        }

        var (left, right) = (Math.Sin((1 - share) * angle) / Math.Sin(angle), Math.Sin(share * angle) / Math.Sin(angle));

        return [.. first.Zip(second, (own, other) => Math.Pow((left * Math.Sqrt(own)) + (right * Math.Sqrt(other)), 2))];
    }
}
