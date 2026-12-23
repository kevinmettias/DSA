using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>A sampler that advances the mutable deterministic PRNG.</summary>
/// <param name="generator">The generator state by reference.</param>
/// <returns>The sampled value.</returns>
public delegate double MonteCarloSampler(ref Pcg32 generator);

/// <summary>Deterministic Monte Carlo estimators driven by the repository PRNG.</summary>
public static class MonteCarlo
{
    /// <summary>Estimates the mean and standard error of a sampler.</summary>
    /// <param name="draw">The sampler receiving the deterministic generator by reference.</param>
    /// <param name="samples">The number of independent draws, positive.</param>
    /// <param name="seed">The deterministic seed.</param>
    /// <returns>The sample mean and standard error of the mean.</returns>
    public static (double Mean, double StandardError) Estimate(
        MonteCarloSampler draw, int samples, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(draw);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samples);
        var generator = new Pcg32(seed);
        var sum = 0.0;
        var sumSquares = 0.0;
        for (var index = 0; index < samples; index++)
        {
            var value = draw(ref generator);
            sum += value;
            sumSquares += value * value;
        }

        var mean = sum / samples;
        if (samples == 1)
        {
            return (mean, 0);
        }

        var variance = Math.Max(0, (sumSquares - (samples * mean * mean)) / (samples - 1));
        return (mean, Math.Sqrt(variance / samples));
    }
}

/// <summary>Finite-state Metropolis-Hastings sampling with symmetric cyclic proposals.</summary>
public static class MetropolisHastings
{
    /// <summary>The Metropolis acceptance ratio min(1, proposed/current).</summary>
    /// <param name="currentTarget">The unnormalized target at the current state, positive.</param>
    /// <param name="proposedTarget">The unnormalized target at the proposal, nonnegative.</param>
    /// <returns>The acceptance probability.</returns>
    public static double AcceptanceProbability(double currentTarget, double proposedTarget)
    {
        if (double.IsNaN(currentTarget) || currentTarget <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(currentTarget));
        }

        if (double.IsNaN(proposedTarget) || proposedTarget < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(proposedTarget));
        }

        return Math.Min(1.0, proposedTarget / currentTarget);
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
        var generator = new Pcg32(seed);
        var frequencies = new double[count];
        var state = 0;
        for (var step = 0; step < burnIn + steps; step++)
        {
            var direction = (generator.NextUInt32() & 1) == 0 ? 1 : count - 1;
            var proposal = (state + direction) % count;
            var uniform = generator.NextUInt32() / (double)uint.MaxValue;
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
