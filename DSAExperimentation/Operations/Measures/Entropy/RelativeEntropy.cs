namespace DSAExperimentation.Operations.Measures.Entropy;

/// <summary>Relative entropy, the Kullback-Leibler divergence, of two finite distributions.</summary>
public static class RelativeEntropy
{
    /// <summary>Computes KL(reference || other) in bits over matching finite distributions.</summary>
    /// <typeparam name="TOutcome">The outcome type.</typeparam>
    /// <param name="reference">The reference distribution.</param>
    /// <param name="other">The comparison distribution.</param>
    /// <returns>The divergence in bits, or positive infinity when other has zero mass where reference has positive mass.</returns>
    public static double KullbackLeibler<TOutcome>(IDistribution<TOutcome> reference, IDistribution<TOutcome> other)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentNullException.ThrowIfNull(other);

        if (reference.Count != other.Count)
        {
            throw new ArgumentException("KL divergence needs matching finite support sizes.", nameof(other));
        }

        var sum = 0.0;

        for (var index = 0; index < reference.Count; index++)
        {
            if (!EqualityComparer<TOutcome>.Default.Equals(reference.OutcomeAt(index), other.OutcomeAt(index)))
            {
                throw new ArgumentException("KL divergence needs matching ordered outcomes.", nameof(other));
            }

            var left = reference.ProbabilityOf(index);
            var right = other.ProbabilityOf(index);

            if (left == 0)
            {
                continue;
            }

            if (right == 0)
            {
                return double.PositiveInfinity;
            }

            sum += left * Math.Log2(left / right);
        }

        return sum;
    }
}
