using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

/// <summary>A metric scaled by a positive factor that depends on the point. Angles stay as they were.</summary>
/// <param name="inner">The metric that is scaled.</param>
/// <param name="factor">The factor of the components, positive at each point where the metric is asked for.</param>
public sealed class ConformalScaledMetric(IRiemannianMetric inner, ISmoothFunction factor) : IRiemannianMetric
{
    private readonly IRiemannianMetric _inner = inner ?? throw new ArgumentNullException(nameof(inner));
    private readonly ISmoothFunction _factor = factor ?? throw new ArgumentNullException(nameof(factor));

    /// <inheritdoc/>
    public int Dimension => _inner.Dimension;

    /// <inheritdoc/>
    public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber>
    {
        var scale = _factor.At(point);

        if (!(scale.Value > 0.0))
        {
            throw new ArgumentOutOfRangeException(nameof(point), "The conformal factor must be positive.");
        }

        return scale * _inner.Component(first, second, point);
    }
}
