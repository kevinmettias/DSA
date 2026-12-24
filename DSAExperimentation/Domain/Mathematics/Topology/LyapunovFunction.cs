namespace DSAExperimentation.Domain.Mathematics.Topology;

// A function V that is zero at the equilibrium, positive everywhere else and never grows along the motion keeps every
// state that starts near the equilibrium near it. Without the first two conditions any constant would pass.
/// <summary>The Lyapunov stability criterion as a checkable law.</summary>
public static class LyapunovFunction
{
    /// <summary>
    /// Checks a Lyapunov function of a discrete dynamical system on sampled states: the equilibrium stays where it is,
    /// V is zero there and positive at every other state, and V does not increase along a step.
    /// </summary>
    /// <param name="step">The one-step map x ↦ f(x).</param>
    /// <param name="lyapunov">The candidate Lyapunov function V(x).</param>
    /// <param name="equilibrium">The equilibrium whose stability V is to show.</param>
    /// <param name="states">The sampled states to check.</param>
    /// <param name="tolerance">The allowed numerical error at the equilibrium and increase along a step.</param>
    /// <returns>True when V is a Lyapunov function on the samples.</returns>
    public static bool IsLyapunov(
        Func<double, double> step,
        Func<double, double> lyapunov,
        double equilibrium,
        IReadOnlyList<double> states,
        double tolerance = 1e-12)
    {
        ArgumentNullException.ThrowIfNull(step);
        ArgumentNullException.ThrowIfNull(lyapunov);
        ArgumentNullException.ThrowIfNull(states);

        return Math.Abs(step(equilibrium) - equilibrium) <= tolerance
            && Math.Abs(lyapunov(equilibrium)) <= tolerance
            && states.All(state => state == equilibrium
                || (lyapunov(state) > 0 && lyapunov(step(state)) <= lyapunov(state) + tolerance));
    }
}
