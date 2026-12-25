namespace DSAExperimentation.Relations.Orders.Preferences;

/// <summary>Criteria under no-probability uncertainty: maximin and minimax regret.</summary>
public static class UncertaintyDecision
{
    /// <summary>The max-min payoff across states of nature.</summary>
    /// <param name="payoffs">One row per action, one column per state.</param>
    /// <returns>The best worst-case payoff.</returns>
    public static double Maximin(double[][] payoffs)
    {
        ArgumentNullException.ThrowIfNull(payoffs);
        if (payoffs.Length == 0 || payoffs[0].Length == 0)
        {
            throw new ArgumentException("The payoff matrix must be nonempty.", nameof(payoffs));
        }

        return payoffs.Max(row => row.Min());
    }

    /// <summary>The minimized maximum regret.</summary>
    /// <param name="payoffs">One row per action, one column per state.</param>
    /// <returns>The minimax regret value.</returns>
    public static double MinimaxRegret(double[][] payoffs)
    {
        ArgumentNullException.ThrowIfNull(payoffs);
        if (payoffs.Length == 0 || payoffs[0].Length == 0)
        {
            throw new ArgumentException("The payoff matrix must be nonempty.", nameof(payoffs));
        }

        var states = payoffs[0].Length;
        var bestPerState = new double[states];
        for (var state = 0; state < states; state++)
        {
            bestPerState[state] = payoffs.Max(row => row[state]);
        }

        return payoffs.Min(row =>
        {
            var regret = 0.0;
            for (var state = 0; state < states; state++)
            {
                regret = Math.Max(regret, bestPerState[state] - row[state]);
            }

            return regret;
        });
    }
}
