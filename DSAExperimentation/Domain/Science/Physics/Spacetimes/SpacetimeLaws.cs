using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Domain.Science.Physics.Spacetimes;

/// <summary>Free fall, the Einstein equation and energy conservation for a given spacetime metric.</summary>
public static class SpacetimeLaws
{
    /// <summary>Checks that a path satisfies the geodesic equation at a parameter: nothing but gravity acts on it.</summary>
    /// <param name="metric">The spacetime metric.</param>
    /// <param name="path">Each coordinate of the path as a function of one affine parameter.</param>
    /// <param name="parameter">The parameter at which to check.</param>
    /// <returns>True when the path is in free fall there.</returns>
    public static bool IsFreeFall(IRiemannianMetric metric, IReadOnlyList<ISmoothFunction> path, double parameter)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(path);
        double[] point = [.. path.Select(coordinate => coordinate.ValueAt(parameter))];
        double[] velocity = [.. path.Select(coordinate => coordinate.DerivativeIn(0).ValueAt(parameter))];
        double[] acceleration = [.. path.Select(coordinate => coordinate.DerivativeIn(0).DerivativeIn(0).ValueAt(parameter))];

        return RiemannianCurvature.IsGeodesic(metric, point, velocity, acceleration);
    }

    /// <summary>
    /// Solves the Einstein equation G = 8πT for the matter that a geometry needs, in units where G and c are one.
    /// </summary>
    /// <param name="metric">The spacetime metric, with time as coordinate zero.</param>
    /// <param name="point">The point.</param>
    /// <returns>
    /// The stress-energy tensor with lower indices. Where g_00 is -1, entry [0,0] is the energy density that an observer at
    /// rest in the coordinates measures; elsewhere it is that density times -g_00.
    /// </returns>
    public static double[,] StressEnergy(IRiemannianMetric metric, double[] point)
    {
        var tensor = RiemannianCurvature.EinsteinTensor(metric, point);

        for (var row = 0; row < tensor.GetLength(0); row++)
        {
            for (var column = 0; column < tensor.GetLength(1); column++)
            {
                tensor[row, column] /= 8 * Math.PI;
            }
        }

        return tensor;
    }

    /// <summary>Checks that energy and momentum are conserved: the Einstein tensor has no divergence.</summary>
    /// <param name="metric">The spacetime metric.</param>
    /// <param name="point">The point.</param>
    /// <param name="tolerance">The largest accepted divergence, in proportion where the curvature is above 1.</param>
    /// <returns>True when the contracted Bianchi identity holds there.</returns>
    public static bool ConservesEnergy(IRiemannianMetric metric, double[] point, double tolerance = 1e-9) =>
        RiemannianCurvature.IsEinsteinDivergenceFree(metric, point, tolerance);
}
