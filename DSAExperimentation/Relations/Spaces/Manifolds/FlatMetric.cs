using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

// The coordinates whose squares count negative come first, as time does in a spacetime. Without any it is the space of
// Euclid.
/// <summary>The metric diag(−1, …, −1, 1, …, 1), which is the same everywhere.</summary>
public sealed class FlatMetric : IRiemannianMetric
{
    private readonly int _negative;

    /// <summary>Makes a flat metric.</summary>
    /// <param name="positive">How many coordinates add the square of their change to a length.</param>
    /// <param name="negative">How many take it away.</param>
    public FlatMetric(int positive, int negative = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(positive);
        ArgumentOutOfRangeException.ThrowIfNegative(negative);
        ArgumentOutOfRangeException.ThrowIfZero(positive + negative, nameof(positive));
        (_negative, Dimension) = (negative, positive + negative);
    }

    /// <inheritdoc/>
    public int Dimension { get; }

    /// <inheritdoc/>
    public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber> => first != second ? 0.0 : first < _negative ? -1.0 : 1.0;
}
