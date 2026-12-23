namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>A finite-state, finite-action discounted Markov decision process.</summary>
/// <param name="StateCount">The number of states.</param>
/// <param name="ActionCount">The number of actions available in every state.</param>
/// <param name="Discount">The discount factor in [0, 1).</param>
/// <param name="Transitions">Transitions[state][action][nextState] probabilities.</param>
/// <param name="Rewards">Rewards[state][action].</param>
public sealed record MarkovDecisionProcess(
    int StateCount,
    int ActionCount,
    double Discount,
    double[][][] Transitions,
    double[][] Rewards)
{
    /// <summary>Whether the process's dimensions and probabilities are well formed.</summary>
    public bool IsWellFormed()
    {
        if (StateCount <= 0 || ActionCount <= 0 || Discount < 0.0 || Discount >= 1.0)
        {
            return false;
        }

        if (Transitions.Length != StateCount || Rewards.Length != StateCount)
        {
            return false;
        }

        for (var state = 0; state < StateCount; state++)
        {
            if (Transitions[state].Length != ActionCount || Rewards[state].Length != ActionCount)
            {
                return false;
            }

            for (var action = 0; action < ActionCount; action++)
            {
                if (Transitions[state][action].Length != StateCount
                    || Transitions[state][action].Any(probability => probability < 0.0)
                    || Math.Abs(Transitions[state][action].Sum() - 1.0) > 1e-9)
                {
                    return false;
                }
            }
        }

        return true;
    }
}

/// <summary>Bellman value iteration as the least fixed point of the Bellman optimality operator.</summary>
public static class BellmanValueIteration
{
    /// <summary>Computes the optimal state values by synchronous Bellman iteration.</summary>
    /// <param name="process">The Markov decision process.</param>
    /// <param name="tolerance">The convergence tolerance.</param>
    /// <param name="maximumIterations">The iteration guard.</param>
    /// <returns>The optimal value of each state.</returns>
    public static double[] Solve(MarkovDecisionProcess process, double tolerance = 1e-12, int maximumIterations = 10_000)
    {
        ArgumentNullException.ThrowIfNull(process);
        if (!process.IsWellFormed())
        {
            throw new ArgumentException("The Markov decision process is not well formed.", nameof(process));
        }

        var values = new double[process.StateCount];

        for (var iteration = 0; iteration < maximumIterations; iteration++)
        {
            var nextValues = new double[process.StateCount];
            var difference = 0.0;

            for (var state = 0; state < process.StateCount; state++)
            {
                var best = double.NegativeInfinity;

                for (var action = 0; action < process.ActionCount; action++)
                {
                    var continuation = 0.0;
                    for (var target = 0; target < process.StateCount; target++)
                    {
                        continuation += process.Transitions[state][action][target] * values[target];
                    }

                    var candidate = process.Rewards[state][action] + (process.Discount * continuation);
                    best = Math.Max(best, candidate);
                }

                nextValues[state] = best;
                difference = Math.Max(difference, Math.Abs(best - values[state]));
            }

            values = nextValues;
            if (difference <= tolerance)
            {
                return values;
            }
        }

        throw new InvalidOperationException("Bellman value iteration did not converge within the iteration guard.");
    }
}
