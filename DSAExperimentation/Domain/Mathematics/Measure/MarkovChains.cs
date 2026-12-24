using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Measure;

// Vector and absorption computations over a finite Markov chain using only its semiring's Add and
// Multiply: Step applies one transition matrix row by row, After applies it a number of times, and
// AbsorptionProbability reads one absorbing state's mass after a bounded number of steps. A
// distribution vector is a finite array of TValue with one entry per state; the engines allocate a
// fresh array per step and never mutate the caller's vector. Many steps need not come close to a
// distribution that a step leaves alone: a chain that alternates between two states never settles.
// Stationary solves for that distribution instead, which takes division, so it is for probabilities.
/// <summary>Semiring-generic Markov-chain iteration and absorption, and the stationary distribution.</summary>
public static class MarkovChains
{
    private const double RowTolerance = 1e-9;

    /// <summary>Advances a distribution by one transition step.</summary>
    /// <typeparam name="TSemiring">The semiring of transition weights.</typeparam>
    /// <typeparam name="TValue">The distribution value type.</typeparam>
    /// <param name="chain">The Markov chain.</param>
    /// <param name="distribution">The current state distribution, one value per state.</param>
    /// <returns>The distribution after one step.</returns>
    public static TValue[] Step<TSemiring, TValue>(IMarkovChain<TSemiring, TValue> chain, TValue[] distribution)
        where TSemiring : struct, ISemiring<TValue>
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(distribution);

        if (distribution.Length != chain.StateCount)
        {
            throw new ArgumentException("The distribution has one entry per state.", nameof(distribution));
        }

        var next = new TValue[chain.StateCount];

        for (var to = 0; to < next.Length; to++)
        {
            next[to] = TSemiring.Zero;
        }

        for (var from = 0; from < distribution.Length; from++)
        {
            for (var to = 0; to < next.Length; to++)
            {
                next[to] = TSemiring.Add(next[to], TSemiring.Multiply(distribution[from], chain.Transition(from, to)));
            }
        }

        return next;
    }

    /// <summary>Iterates a starting distribution through the transition matrix.</summary>
    /// <typeparam name="TSemiring">The semiring of transition weights.</typeparam>
    /// <typeparam name="TValue">The distribution value type.</typeparam>
    /// <param name="chain">The Markov chain.</param>
    /// <param name="initial">The starting distribution.</param>
    /// <param name="steps">How many transition steps to take, zero or more.</param>
    /// <returns>The distribution after the given number of steps.</returns>
    public static TValue[] After<TSemiring, TValue>(
        IMarkovChain<TSemiring, TValue> chain, TValue[] initial, int steps)
        where TSemiring : struct, ISemiring<TValue>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        ArgumentNullException.ThrowIfNull(initial);

        var current = (TValue[])initial.Clone();

        for (var step = 0; step < steps; step++)
        {
            current = Step(chain, current);
        }

        return current;
    }

    /// <summary>Finds the one distribution that a step of a chain of probabilities leaves as it is.</summary>
    /// <typeparam name="TSemiring">The semiring of the probabilities, with the usual sum and product.</typeparam>
    /// <param name="chain">The Markov chain, whose rows add up to 1.</param>
    /// <returns>The share of time that the chain spends in each state in the long run.</returns>
    /// <exception cref="InvalidOperationException">
    /// The chain can be caught in one of several groups of states, and each has a stationary distribution of its own.
    /// </exception>
    public static double[] Stationary<TSemiring>(IMarkovChain<TSemiring, double> chain)
        where TSemiring : struct, ISemiring<double>
    {
        ArgumentNullException.ThrowIfNull(chain);
        var states = RecurrentStates(chain);
        var size = states.Length;
        var transitions = new double[size, size];

        for (var from = 0; from < size; from++)
        {
            for (var to = 0; to < size; to++)
            {
                transitions[from, to] = chain.Transition(states[from], states[to]);
            }
        }

        // Grassmann, Taksar and Heyman: watch the chain only while it is in the states before the last one. A visit to
        // the last one becomes a direct step from where it was entered to where it left. No subtraction is needed.
        for (var last = size - 1; last > 0; last--)
        {
            var leaving = Enumerable.Range(0, last).Sum(to => transitions[last, to]);

            for (var from = 0; from < last; from++)
            {
                transitions[from, last] /= leaving;

                for (var to = 0; to < last; to++)
                {
                    transitions[from, to] += transitions[from, last] * transitions[last, to];
                }
            }
        }

        var shares = new double[chain.StateCount];
        shares[states[0]] = 1.0;

        for (var to = 1; to < size; to++)
        {
            shares[states[to]] = Enumerable.Range(0, to).Sum(from => shares[states[from]] * transitions[from, to]);
        }

        var total = shares.Sum();

        return [.. shares.Select(share => share / total)];
    }

    // The states that the chain returns to from everywhere it can go. All others are left for good.
    private static int[] RecurrentStates<TSemiring>(IMarkovChain<TSemiring, double> chain)
        where TSemiring : struct, ISemiring<double>
    {
        var all = Enumerable.Range(0, chain.StateCount).ToArray();
        var reaches = new bool[all.Length, all.Length];

        foreach (var from in all)
        {
            if (!all.All(to => chain.Transition(from, to) >= 0.0)
                || !(Math.Abs(all.Sum(to => chain.Transition(from, to)) - 1.0) <= RowTolerance))
            {
                throw new ArgumentException("Every row must consist of probabilities that add up to 1.", nameof(chain));
            }

            foreach (var to in all)
            {
                reaches[from, to] = from == to || chain.Transition(from, to) > 0.0;
            }
        }

        foreach (var through in all)
        {
            foreach (var from in all)
            {
                foreach (var to in all)
                {
                    reaches[from, to] |= reaches[from, through] && reaches[through, to];
                }
            }
        }

        int[] recurrent = [.. all.Where(from => all.All(to => !reaches[from, to] || reaches[to, from]))];
        if (recurrent.Length == 0 || Array.Exists(recurrent, state => !reaches[recurrent[0], state]))
        {
            throw new InvalidOperationException("The chain has no state, or groups of states that it never leaves.");
        }

        return recurrent;
    }

    /// <summary>Finds the probability mass in one state after a bounded number of steps.</summary>
    /// <typeparam name="TSemiring">The semiring of transition weights.</typeparam>
    /// <typeparam name="TValue">The distribution value type.</typeparam>
    /// <param name="chain">The Markov chain.</param>
    /// <param name="initial">The starting distribution.</param>
    /// <param name="state">The state whose mass is read, such as an absorbing state.</param>
    /// <param name="steps">How many transition steps to take.</param>
    /// <returns>The mass at <paramref name="state"/> after <paramref name="steps"/> steps.</returns>
    public static TValue AbsorptionProbability<TSemiring, TValue>(
        IMarkovChain<TSemiring, TValue> chain, TValue[] initial, int state, int steps)
        where TSemiring : struct, ISemiring<TValue>
    {
        ArgumentNullException.ThrowIfNull(chain);

        if ((uint)state >= (uint)chain.StateCount)
        {
            throw new ArgumentOutOfRangeException(nameof(state));
        }

        return After(chain, initial, steps)[state];
    }
}
