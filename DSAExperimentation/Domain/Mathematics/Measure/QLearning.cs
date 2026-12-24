using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

// Value iteration needs the probabilities of the process; this only needs to be shown where an action led. Each sample
// moves one entry of the table part of the way to its reward plus the discounted best entry of the next state, so it is
// the Bellman operator applied one entry at a time to samples. When all transitions are certain and the rate is 1, a
// sample is the whole expectation and the table reaches the fixed point itself.
/// <summary>Learns the value of every action of a decision process from sampled transitions.</summary>
public static class QLearning
{
    private const double UnitsInARandomWord = 4294967296.0;

    /// <summary>Updates the table along random state and action pairs.</summary>
    /// <param name="process">The process to sample.</param>
    /// <param name="samples">The number of transitions to sample.</param>
    /// <param name="rate">The learning rate at the n-th visit of an entry, counted from 1.</param>
    /// <param name="seed">The seed of the random numbers.</param>
    /// <returns>The learned value of each action in each state.</returns>
    public static double[][] Learn(MarkovDecisionProcess process, int samples, Func<int, double> rate, ulong seed)
    {
        ArgumentNullException.ThrowIfNull(process);
        ArgumentNullException.ThrowIfNull(rate);
        ArgumentOutOfRangeException.ThrowIfNegative(samples);
        if (!process.IsWellFormed())
        {
            throw new ArgumentException("The Markov decision process is not well formed.", nameof(process));
        }

        var random = new Pcg32(seed);
        var values = Enumerable.Range(0, process.StateCount).Select(_ => new double[process.ActionCount]).ToArray();
        var visits = Enumerable.Range(0, process.StateCount).Select(_ => new int[process.ActionCount]).ToArray();

        for (var sample = 0; sample < samples; sample++)
        {
            var state = (int)(Fraction(ref random) * process.StateCount);
            var action = (int)(Fraction(ref random) * process.ActionCount);
            var next = Next(process.Transitions[state][action], Fraction(ref random));
            var target = process.Rewards[state][action] + (process.Discount * values[next].Max());
            visits[state][action]++;
            values[state][action] += rate(visits[state][action]) * (target - values[state][action]);
        }

        return values;
    }

    private static double Fraction(ref Pcg32 random) => random.NextUInt32() / UnitsInARandomWord;

    // The last state with any probability takes what rounding leaves over.
    private static int Next(double[] probabilities, double fraction)
    {
        var last = 0;
        for (var state = 0; state < probabilities.Length; state++)
        {
            if (probabilities[state] <= 0.0)
            {
                continue;
            }

            last = state;
            fraction -= probabilities[state];
            if (fraction < 0.0)
            {
                break;
            }
        }

        return last;
    }
}
