using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Relations.Maps.Probabilistic;

/// <summary>A probabilistic membership filter: no false negatives, bounded false positives.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public interface IMembershipFilter<in TItem>
{
    /// <summary>Adds an item to the filter.</summary>
    /// <param name="item">The item.</param>
    void Add(TItem item);

    /// <summary>Says whether an item might be present (never false-negative).</summary>
    /// <param name="item">The item.</param>
    /// <returns>False when certainly absent; true when present or a false positive.</returns>
    bool MightContain(TItem item);
}

/// <summary>A probabilistic cardinality estimator.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public interface ICardinalityEstimator<in TItem>
{
    /// <summary>Adds an item to the sketch.</summary>
    /// <param name="item">The item.</param>
    void Add(TItem item);

    /// <summary>The current cardinality estimate.</summary>
    long Estimate { get; }
}

/// <summary>A quantile sketch estimating order statistics of a stream.</summary>
public interface IQuantileSketch
{
    /// <summary>Adds a sample value.</summary>
    /// <param name="value">The value.</param>
    void Add(double value);

    /// <summary>Estimates the value at a cumulative probability.</summary>
    /// <param name="probability">The probability.</param>
    /// <returns>The approximate quantile.</returns>
    double Quantile(UnitInterval probability);
}

/// <summary>A frequency sketch estimating item multiplicities.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public interface IFrequencySketch<in TItem>
{
    /// <summary>Adds one occurrence of an item.</summary>
    /// <param name="item">The item.</param>
    void Add(TItem item);

    /// <summary>Estimates the item's frequency.</summary>
    /// <param name="item">The item.</param>
    /// <returns>The estimated count.</returns>
    long Estimate(TItem item);
}
