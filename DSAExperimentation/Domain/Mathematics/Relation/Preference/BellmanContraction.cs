namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite Bellman contraction fixed-point iteration witness.</summary>
public static class BellmanContraction
{
    /// <summary>Iterates a discounted Bellman operator to its unique fixed point.</summary>
    /// <param name="bellman">The contraction operator T.</param>
    /// <param name="initial">The initial value estimate.</param>
    /// <param name="discount">The discount factor in [0, 1).</param>
    /// <param name="tolerance">The convergence tolerance.</param>
    /// <returns>The fixed point v = T v.</returns>
    public static double Solve(
        Func<double, double> bellman, double initial, double discount, double tolerance = 1e-12)
    {
        ArgumentNullException.ThrowIfNull(bellman);
        if (discount < 0 || discount >= 1 || tolerance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(discount));
        }

        var value = initial;
        for (var iteration = 0; iteration < 10_000; iteration++)
        {
            var next = bellman(value);
            if (Math.Abs(next - value) <= tolerance)
            {
                return next;
            }

            value = next;
        }

        throw new InvalidOperationException("Bellman iteration did not converge.");
    }
}
