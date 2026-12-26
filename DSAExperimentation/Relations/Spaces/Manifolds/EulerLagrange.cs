using DSAExperimentation.Transformations.RealFunctions.Smooth;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

/// <summary>Discrete Euler-Lagrange stationarity of a path as a checkable law.</summary>
public static class EulerLagrange
{
    /// <summary>
    /// The discrete Euler-Lagrange residual at an interior path point: ∂₂L(x_{i-1}, x_i) + ∂₁L(x_i, x_{i+1}).
    /// A path is a stationary point of the action when every residual is zero.
    /// </summary>
    /// <param name="lagrangian">The transition Lagrangian L(previous, next).</param>
    /// <param name="path">The path values.</param>
    /// <param name="index">The interior path index.</param>
    /// <returns>The stationarity residual.</returns>
    public static double EulerLagrangeResidual(ISmoothFunction lagrangian, IReadOnlyList<double> path, int index)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);
        ArgumentNullException.ThrowIfNull(path);

        if (index <= 0 || index >= path.Count - 1)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Need an interior path index.");
        }

        return lagrangian.DerivativeIn(1).ValueAt(path[index - 1], path[index])
            + lagrangian.DerivativeIn(0).ValueAt(path[index], path[index + 1]);
    }

    /// <summary>Whether every interior point of a path is stationary for the discrete Lagrangian.</summary>
    /// <param name="lagrangian">The transition Lagrangian.</param>
    /// <param name="path">The path values.</param>
    /// <param name="tolerance">The residual tolerance.</param>
    /// <returns>True when every interior residual is within tolerance of zero.</returns>
    public static bool IsStationary(ISmoothFunction lagrangian, IReadOnlyList<double> path, double tolerance = 1e-9)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);
        ArgumentNullException.ThrowIfNull(path);

        for (var index = 1; index < path.Count - 1; index++)
        {
            if (!(Math.Abs(EulerLagrangeResidual(lagrangian, path, index)) <= tolerance))
            {
                return false;
            }
        }

        return true;
    }
}
