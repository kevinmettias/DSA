namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite Bellman contraction fixed-point iteration witness.</summary>
public static class BellmanContraction
{
    // A step this small beside the value itself is rounding, not movement.
    private const double RoundingShare = 1e-13;

    /// <summary>Iterates a discounted Bellman operator to its unique fixed point.</summary>
    /// <remarks>
    /// Banach's estimates give both bounds: after a step of size s the error is at most s·γ/(1 − γ), and
    /// the k-th step is at most γ^(k−1) times the first, so the number of iterations is known in advance.
    /// It grows as 1/(1 − γ).
    /// </remarks>
    /// <param name="bellman">The contraction operator T.</param>
    /// <param name="initial">The initial value estimate.</param>
    /// <param name="discount">The discount factor γ in [0, 1), which T contracts by.</param>
    /// <param name="tolerance">The largest error allowed, down to what rounding permits.</param>
    /// <returns>The fixed point v = T v.</returns>
    /// <exception cref="InvalidOperationException">The operator does not contract by the discount.</exception>
    public static double Solve(
        Func<double, double> bellman, double initial, double discount, double tolerance = 1e-12)
    {
        ArgumentNullException.ThrowIfNull(bellman);
        if (discount < 0 || discount >= 1 || tolerance <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(discount));
        }

        var errorPerStep = discount / (1 - discount);
        var value = bellman(initial);
        var step = Math.Abs(value - initial);
        var iterationsNeeded = Math.Log(tolerance * (1 - discount) / step) / Math.Log(discount);

        for (var iteration = 1; iteration < iterationsNeeded && step * errorPerStep > tolerance; iteration++)
        {
            var next = bellman(value);
            step = Math.Abs(next - value);
            value = next;
        }

        if (step * errorPerStep <= tolerance || step <= RoundingShare * Math.Abs(value))
        {
            return value;
        }

        throw new InvalidOperationException("The operator does not contract by the given discount.");
    }
}
