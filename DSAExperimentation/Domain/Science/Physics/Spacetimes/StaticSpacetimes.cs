using DSAExperimentation.Relations.Spaces.Manifolds;

namespace DSAExperimentation.Domain.Science.Physics.Spacetimes;

/// <summary>Spacetimes in which nothing changes with time and every clock at rest runs alike. Time is coordinate 0.</summary>
public static class StaticSpacetimes
{
    /// <summary>The spacetime −dt² + g of a space.</summary>
    /// <param name="space">The metric g of the space.</param>
    /// <returns>The product of time and the space.</returns>
    public static IRiemannianMetric Of(IRiemannianMetric space) => new ProductMetric(new FlatMetric(0, negative: 1), space);

    /// <summary>Minkowski's spacetime, whose space is flat as well.</summary>
    /// <param name="spaceDimension">How many dimensions the space has.</param>
    /// <returns>The metric diag(−1, 1, …, 1).</returns>
    public static IRiemannianMetric Flat(int spaceDimension) => new FlatMetric(spaceDimension, negative: 1);
}
