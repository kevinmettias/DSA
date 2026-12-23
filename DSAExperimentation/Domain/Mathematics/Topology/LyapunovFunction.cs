namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>The Lyapunov stability criterion as a checkable law.</summary>
public static class LyapunovFunction
{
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
