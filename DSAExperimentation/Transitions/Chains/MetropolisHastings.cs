using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Transitions.Chains;

/// <summary>Finite-state Metropolis-Hastings sampling with symmetric cyclic proposals.</summary>
public static class MetropolisHastings
{
    /// <summary>The Metropolis acceptance ratio min(1, proposed/current).</summary>
    /// <param name="currentTarget">The unnormalized target at the current state, positive.</param>
    /// <param name="proposedTarget">The unnormalized target at the proposal, nonnegative.</param>
    /// <returns>The acceptance probability.</returns>
    public static UnitInterval AcceptanceProbability(double currentTarget, double proposedTarget)
    {
        if (double.IsNaN(currentTarget) || currentTarget <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(currentTarget));
        }

        if (double.IsNaN(proposedTarget) || proposedTarget < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(proposedTarget));
        }

        return new UnitInterval(Math.Min(1.0, proposedTarget / currentTarget));
    }

    /// <summary>Runs a symmetric random-walk Metropolis chain on a finite cycle.</summary>
    /// <param name="target">The positive unnormalized target weights.</param>
    /// <param name="steps">The number of retained samples, positive.</param>
    /// <param name="burnIn">The number of initial proposals discarded.</param>
    /// <param name="seed">The deterministic generator seed.</param>
    /// <returns>The empirical state frequencies after burn-in.</returns>
    public static double[] SampleStationary(
        IReadOnlyList<double> target, int steps, int burnIn = 0, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(steps);
        ArgumentOutOfRangeException.ThrowIfNegative(burnIn);
        if (target.Count == 0 || target.Any(weight => double.IsNaN(weight) || weight <= 0))
        {
            throw new ArgumentException("Target weights must be nonempty and strictly positive.", nameof(target));
        }

        var count = target.Count;
        var generator = new DSAExperimentation.Domain.Computing.Pseudorandom.Pcg32(seed);
        var frequencies = new double[count];
        var state = 0;
        for (var step = 0; step < burnIn + steps; step++)
        {
            var direction = (generator.NextUInt32() & 1) == 0 ? 1 : count - 1;
            var proposal = (state + direction) % count;
            var uniform = generator.NextFraction();
            if (uniform <= AcceptanceProbability(target[state], target[proposal]))
            {
                state = proposal;
            }

            if (step >= burnIn)
            {
                frequencies[state]++;
            }
        }

        for (var index = 0; index < count; index++)
        {
            frequencies[index] /= steps;
        }

        return frequencies;
    }
}
