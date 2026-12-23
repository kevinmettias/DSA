namespace DSAExperimentation.Domain.Mathematics.Relation.Preference;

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
