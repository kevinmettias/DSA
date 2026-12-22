using DSAExperimentation.Algorithms.Sequences.Sampling;
using DSAExperimentation.Domain.Mathematics.Probability;

namespace DSAExperimentation.Algorithms.Probability;

// The existing AliasSampler and PrefixSumSampler engines over an IDistribution's integer weights:
// the distribution is the normalized probability measure, the two samplers are the algorithms that
// draw an outcome index from a caller-drawn column/ticket or ticket. The adapters copy the weights
// into the sampler constructors and never reimplement probability arithmetic.
/// <summary>Builds the existing alias and prefix-sum sampling engines from a finite distribution.</summary>
public static class DistributionSamplers
{
    /// <summary>Builds the constant-time alias sampler for a distribution's weights.</summary>
    /// <typeparam name="TOutcome">The distribution's outcome type.</typeparam>
    /// <param name="distribution">The finite normalized distribution.</param>
    /// <returns>The alias sampler over the same indices.</returns>
    public static AliasSampler AliasOf<TOutcome>(IDistribution<TOutcome> distribution) =>
        new(WeightsOf(distribution));

    /// <summary>Builds the prefix-sum sampler for a distribution's weights.</summary>
    /// <typeparam name="TOutcome">The distribution's outcome type.</typeparam>
    /// <param name="distribution">The finite normalized distribution.</param>
    /// <returns>The prefix-sum sampler over the same indices.</returns>
    public static PrefixSumSampler PrefixSumOf<TOutcome>(IDistribution<TOutcome> distribution) =>
        new(WeightsOf(distribution));

    private static int[] WeightsOf<TOutcome>(IDistribution<TOutcome> distribution)
    {
        ArgumentNullException.ThrowIfNull(distribution);
        var weights = new int[distribution.Count];

        for (var index = 0; index < weights.Length; index++)
        {
            weights[index] = distribution.WeightAt(index);
        }

        return weights;
    }
}
