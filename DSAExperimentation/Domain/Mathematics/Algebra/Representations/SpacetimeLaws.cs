using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>Free fall, the Einstein equation and energy conservation for a given spacetime metric.</summary>
public static class SpacetimeLaws
{
    private const double DifferenceStep = 1e-2;

    /// <summary>Checks that a path satisfies the geodesic equation at a parameter: nothing but gravity acts on it.</summary>
    /// <param name="metric">The spacetime metric.</param>
    /// <param name="path">The coordinates of the path as a function of an affine parameter.</param>
    /// <param name="parameter">The parameter at which to check.</param>
    /// <returns>True when the path is in free fall there.</returns>
    public static bool IsFreeFall(IRiemannianMetric metric, Func<double, double[]> path, double parameter)
    {
        ArgumentNullException.ThrowIfNull(metric);
        ArgumentNullException.ThrowIfNull(path);
        double[][] samples = [.. Enumerable.Range(-2, 5).Select(step => path(parameter + (step * DifferenceStep)))];
        var coordinates = Enumerable.Range(0, metric.Dimension).ToArray();

        // Five-point differences, whose error is of the fourth order in the step.
        double[] velocity = [.. coordinates.Select(index =>
            ((8 * (samples[3][index] - samples[1][index])) - (samples[4][index] - samples[0][index]))
            / (12 * DifferenceStep))];
        double[] acceleration = [.. coordinates.Select(index =>
            ((16 * (samples[1][index] + samples[3][index])) - (samples[0][index] + samples[4][index])
                - (30 * samples[2][index]))
            / (12 * DifferenceStep * DifferenceStep))];

        // Each coordinate is rounded, and the differences divide that error by the square of the step.
        var rounding = 1e-13 * samples.Max(sample => sample.Max(Math.Abs)) / (DifferenceStep * DifferenceStep);

        return RiemannianCurvature.IsGeodesic(metric, samples[2], velocity, acceleration, rounding);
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
    public static bool ConservesEnergy(IRiemannianMetric metric, double[] point, double tolerance = 1e-3) =>
        RiemannianCurvature.IsEinsteinDivergenceFree(metric, point, tolerance);
}
