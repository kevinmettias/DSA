namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

/// <summary>Finite envelope-theorem value-function derivative and optimizer partial.</summary>
public static class EnvelopeTheorem
{
    /// <summary>The value function V(p) = max_x (−x² + p x) = p²/4.</summary>
    /// <param name="parameter">The parameter p.</param>
    /// <returns>The optimized value.</returns>
    public static double Value(double parameter) => parameter * parameter / 4.0;

    /// <summary>Finite-difference derivative of the value function.</summary>
    /// <param name="parameter">The parameter p.</param>
    /// <param name="step">The finite-difference step.</param>
    /// <returns>The numerical derivative.</returns>
    public static double ValueDerivative(double parameter, double step = 1e-5)
    {
        if (step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(step));
        }

        return (Value(parameter + step) - Value(parameter - step)) / (2 * step);
    }

    /// <summary>The Lagrangian partial derivative ∂f/∂p at the optimizer x* = p/2.</summary>
    /// <param name="parameter">The parameter p.</param>
    /// <returns>The partial derivative x*.</returns>
    public static double PartialDerivativeAtOptimizer(double parameter) => parameter / 2.0;
}
