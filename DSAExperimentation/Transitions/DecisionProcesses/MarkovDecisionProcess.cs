using DSAExperimentation.Domain.Computing.FloatingPoint;

namespace DSAExperimentation.Transitions.DecisionProcesses;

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
        if (StateCount <= 0 || ActionCount <= 0 || !(Discount >= 0.0 && Discount < 1.0))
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
                    || !Transitions[state][action].All(probability => probability >= 0.0)
                    || !(Math.Abs(Transitions[state][action].Sum() - 1.0) <= 1e-9)
                    || !double.IsFinite(Rewards[state][action]))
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
    private const double RoundingUnits = 4 * Binary64.MachineEpsilon;

    /// <summary>Computes the optimal state values by synchronous Bellman iteration.</summary>
    /// <param name="process">The Markov decision process.</param>
    /// <param name="tolerance">The accepted error, as a fraction of the largest value.</param>
    /// <param name="maximumIterations">
    /// The iteration guard. The number of iterations that are needed grows as 1/(1 - discount).
    /// </param>
    /// <returns>The optimal value of each state.</returns>
    public static double[] Solve(
        MarkovDecisionProcess process, double tolerance = 1e-12, int maximumIterations = int.MaxValue)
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
            var largest = values.Max(Math.Abs);

            // Every further change is smaller by the discount, so all of them together are at most
            // difference·γ/(1-γ). Rounding keeps the change from vanishing, so one of a few units in the last place
            // is as far as the iteration can get.
            if (difference * process.Discount <= tolerance * largest * (1 - process.Discount)
                || difference <= RoundingUnits * largest)
            {
                return values;
            }
        }

        throw new InvalidOperationException("Bellman value iteration did not converge within the iteration guard.");
    }
}
