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

/// <summary>Finite Shephard, Hotelling, Roy and Myerson envelope corollary witnesses.</summary>
public static class EnvelopeCorollaries
{
    /// <summary>Shephard's lemma: ∂c/∂p for c(p,u)=p·u equals Hicksian demand u.</summary>
    /// <param name="price">The price p.</param>
    /// <param name="utility">The utility level u.</param>
    /// <returns>The Hicksian demand.</returns>
    public static double ShephardHicksianDemand(double price, double utility) => utility;

    /// <summary>Hotelling's lemma: ∂π/∂p for π(p)=p²/4 equals supply p/2.</summary>
    /// <param name="price">The output price p.</param>
    /// <returns>The profit-maximizing supply.</returns>
    public static double HotellingSupply(double price) => price / 2.0;

    /// <summary>Roy's identity: −(∂v/∂p)/(∂v/∂y) for v=y/p equals y/p.</summary>
    /// <param name="price">The price p.</param>
    /// <param name="income">The income y.</param>
    /// <returns>The Marshallian demand.</returns>
    public static double RoyDemand(double price, double income) => income / price;

    /// <summary>Myerson revenue equivalence: fixed allocation expected revenue equals expected virtual value.</summary>
    /// <param name="allocationProbability">The allocation probability.</param>
    /// <param name="virtualValue">The expected virtual value.</param>
    /// <returns>The expected revenue.</returns>
    public static double MyersonExpectedRevenue(double allocationProbability, double virtualValue) =>
        allocationProbability * virtualValue;
}

/// <summary>Finite two-by-two zero-sum minimax value and mixed-strategy saddle witness.</summary>
public static class ZeroSumGame
{
    /// <summary>Computes the minimax value of a two-by-two zero-sum payoff matrix.</summary>
    /// <param name="payoff">The two-by-two row-player payoff matrix.</param>
    /// <returns>The game value.</returns>
    public static double MinimaxValue(double[,] payoff)
    {
        ArgumentNullException.ThrowIfNull(payoff);
        if (payoff.GetLength(0) != 2 || payoff.GetLength(1) != 2)
        {
            throw new ArgumentException("Only two-by-two zero-sum payoff matrices are supported.", nameof(payoff));
        }

        var a = payoff[0, 0];
        var b = payoff[0, 1];
        var c = payoff[1, 0];
        var d = payoff[1, 1];
        var lower = Math.Max(Math.Min(a, b), Math.Min(c, d));
        var upper = Math.Min(Math.Max(a, c), Math.Max(b, d));
        if (Math.Abs(upper - lower) <= 1e-12)
        {
            return lower;
        }

        var denominator = a - b - c + d;
        if (Math.Abs(denominator) <= 1e-12)
        {
            throw new InvalidOperationException("Game has no unique mixed saddle.");
        }

        return ((a * d) - (b * c)) / denominator;
    }
}
