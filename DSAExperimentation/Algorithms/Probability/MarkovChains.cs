using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Algorithms.Probability;

// Vector and absorption computations over a finite Markov chain using only its semiring's Add and
// Multiply: Step applies one transition matrix row by row, Stationary iterates a starting
// distribution, and AbsorptionProbability reads one absorbing state's mass after a bounded number
// of steps. A distribution vector is a finite array of TValue with one entry per state; the engines
// allocate a fresh array per step and never mutate the caller's vector.
/// <summary>Semiring-generic Markov-chain iteration, stationary and absorption engines.</summary>
public static class MarkovChains
{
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
    /// <param name="iterations">How many transition steps to take, zero or more.</param>
    /// <returns>The distribution after the given number of steps.</returns>
    public static TValue[] Stationary<TSemiring, TValue>(
        IMarkovChain<TSemiring, TValue> chain, TValue[] initial, int iterations)
        where TSemiring : struct, ISemiring<TValue>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(iterations);
        ArgumentNullException.ThrowIfNull(initial);

        var current = (TValue[])initial.Clone();

        for (var step = 0; step < iterations; step++)
        {
            current = Step(chain, current);
        }

        return current;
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

        var distribution = Stationary(chain, initial, steps);
        return distribution[state];
    }
}
