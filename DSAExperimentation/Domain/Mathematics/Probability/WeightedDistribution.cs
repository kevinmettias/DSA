namespace DSAExperimentation.Domain.Mathematics.Probability;

// A finite distribution built from outcomes and nonnegative integer weights: probability i is
// weight_i / sum(weights), the integer weights themselves are what AliasSampler and
// PrefixSumSampler consume, and expectation is the weighted average. The constructor validates the
// finite support: same nonzero length, nonnegative weights, at least one positive weight.
/// <summary>A finite discrete distribution given by integer weights.</summary>
/// <typeparam name="TOutcome">The outcome type.</typeparam>
public sealed class WeightedDistribution<TOutcome> : IDistribution<TOutcome>
{
    private readonly TOutcome[] _outcomes;
    private readonly int[] _weights;
    private readonly double _total;

    /// <summary>Builds a distribution from outcomes and their integer weights.</summary>
    /// <param name="outcomes">The outcomes, at least one.</param>
    /// <param name="weights">The nonnegative weights, the same length as outcomes, with positive total.</param>
    public WeightedDistribution(IReadOnlyList<TOutcome> outcomes, IReadOnlyList<int> weights)
    {
        ArgumentNullException.ThrowIfNull(outcomes);
        ArgumentNullException.ThrowIfNull(weights);

        if (outcomes.Count == 0 || outcomes.Count != weights.Count)
        {
            throw new ArgumentException("A distribution needs a nonempty outcome list and one weight per outcome.");
        }

        long total = 0;

        foreach (var weight in weights)
        {
            if (weight < 0)
            {
                throw new ArgumentException("Distribution weights must be nonnegative.", nameof(weights));
            }

            total += weight;
        }

        if (total == 0)
        {
            throw new ArgumentException("A distribution needs at least one positive weight.", nameof(weights));
        }

        _outcomes = [.. outcomes];
        _weights = [.. weights];
        _total = total;
    }

    /// <inheritdoc/>
    public int Count => _outcomes.Length;

    /// <inheritdoc/>
    public TOutcome OutcomeAt(int index) => _outcomes[index];

    /// <inheritdoc/>
    public int WeightAt(int index) => _weights[index];

    /// <inheritdoc/>
    public double ProbabilityOf(int index) => _weights[index] / _total;

    /// <inheritdoc/>
    public double ProbabilityOf(Func<TOutcome, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        var sum = 0;

        for (var index = 0; index < _outcomes.Length; index++)
        {
            if (predicate(_outcomes[index]))
            {
                sum += _weights[index];
            }
        }

        return sum / _total;
    }

    /// <inheritdoc/>
    public double Expectation(Func<TOutcome, double> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var sum = 0.0;

        for (var index = 0; index < _outcomes.Length; index++)
        {
            sum += _weights[index] * value(_outcomes[index]);
        }

        return sum / _total;
    }
}
