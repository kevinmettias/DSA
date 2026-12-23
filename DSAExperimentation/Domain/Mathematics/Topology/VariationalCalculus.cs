namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>Discrete Euler-Lagrange stationarity and the Lyapunov stability criterion as checkable laws.</summary>
public static class VariationalCalculus
{
    private const double Step = 1e-5;

    /// <summary>
    /// The discrete Euler-Lagrange residual at an interior path point: ∂₂L(x_{i-1}, x_i) + ∂₁L(x_i, x_{i+1}).
    /// A path is a stationary point of the action when every residual is zero.
    /// </summary>
    /// <param name="lagrangian">The transition Lagrangian L(previous, next).</param>
    /// <param name="path">The path values.</param>
    /// <param name="index">The interior path index.</param>
    /// <returns>The stationarity residual.</returns>
    public static double EulerLagrangeResidual(
        Func<double, double, double> lagrangian, IReadOnlyList<double> path, int index)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);
        ArgumentNullException.ThrowIfNull(path);
        if (index <= 0 || index >= path.Count - 1)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Need an interior path index.");
        }

        var previous = path[index - 1];
        var current = path[index];
        var next = path[index + 1];
        var secondDerivative = (lagrangian(previous, current + Step) - lagrangian(previous, current - Step)) / (2.0 * Step);
        var firstDerivative = (lagrangian(current + Step, next) - lagrangian(current - Step, next)) / (2.0 * Step);
        return secondDerivative + firstDerivative;
    }

    /// <summary>Whether every interior point of a path is stationary for the discrete Lagrangian.</summary>
    /// <param name="lagrangian">The transition Lagrangian.</param>
    /// <param name="path">The path values.</param>
    /// <param name="tolerance">The residual tolerance.</param>
    /// <returns>True when every interior residual is within tolerance of zero.</returns>
    public static bool IsStationary(
        Func<double, double, double> lagrangian, IReadOnlyList<double> path, double tolerance = 1e-5)
    {
        ArgumentNullException.ThrowIfNull(lagrangian);
        ArgumentNullException.ThrowIfNull(path);

        for (var index = 1; index < path.Count - 1; index++)
        {
            if (Math.Abs(EulerLagrangeResidual(lagrangian, path, index)) > tolerance)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Checks a Lyapunov function along a discrete dynamical system: V is nonnegative and never
    /// increases along one step from any sampled state.
    /// </summary>
    /// <param name="step">The one-step map x ↦ f(x).</param>
    /// <param name="lyapunov">The candidate Lyapunov function V(x).</param>
    /// <param name="states">The sampled states to check.</param>
    /// <param name="tolerance">The allowed numerical increase.</param>
    /// <returns>True when V is a Lyapunov function on the samples.</returns>
    public static bool IsLyapunov(
        Func<double, double> step,
        Func<double, double> lyapunov,
        IReadOnlyList<double> states,
        double tolerance = 1e-12)
    {
        ArgumentNullException.ThrowIfNull(step);
        ArgumentNullException.ThrowIfNull(lyapunov);
        ArgumentNullException.ThrowIfNull(states);

        foreach (var state in states)
        {
            var before = lyapunov(state);
            if (before < -tolerance || lyapunov(step(state)) > before + tolerance)
            {
                return false;
            }
        }

        return true;
    }
}
