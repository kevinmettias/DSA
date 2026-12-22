namespace DSAExperimentation.Domain.Mathematics.Probability;

// A finite discrete probability distribution: a nonempty finite outcome set with nonnegative
// probabilities summing to one. It exposes the measure of one outcome or an event, its expectation
// of a real-valued function, and integer weights the existing AliasSampler and PrefixSumSampler
// engines can sample from. The laws are normalization, nonnegativity, additivity over disjoint
// events and linearity of expectation; the distribution is the fact, a sampler is an engine.
/// <summary>A normalized probability measure over a finite set of outcomes.</summary>
/// <typeparam name="TOutcome">The outcome type.</typeparam>
public interface IDistribution<TOutcome>
{
    /// <summary>The number of outcomes in the finite support.</summary>
    int Count { get; }

    /// <summary>The outcome at a zero-based index.</summary>
    /// <param name="index">The outcome index.</param>
    /// <returns>The outcome at that index.</returns>
    TOutcome OutcomeAt(int index);

    /// <summary>The nonnegative sampling weight of an outcome.</summary>
    /// <param name="index">The outcome index.</param>
    /// <returns>The integer weight the samplers scale.</returns>
    int WeightAt(int index);

    /// <summary>The probability of one outcome.</summary>
    /// <param name="index">The outcome index.</param>
    /// <returns>The outcome's probability.</returns>
    double ProbabilityOf(int index);

    /// <summary>The probability of an event, the sum over outcomes satisfying the predicate.</summary>
    /// <param name="predicate">The event predicate.</param>
    /// <returns>The event's probability.</returns>
    double ProbabilityOf(Func<TOutcome, bool> predicate);

    /// <summary>The expected value of a real-valued function over the outcomes.</summary>
    /// <param name="value">The function whose expectation is computed.</param>
    /// <returns>The expectation.</returns>
    double Expectation(Func<TOutcome, double> value);
}
