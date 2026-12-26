using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Relations.Spaces.Manifolds;

// The square of a length is the sum of its squares in the two manifolds, g₁ + s²·g₂, where s says how many times longer the
// second manifold's lengths are at a point of the first. With s = 1 it is the plain product. The plane in polar coordinates
// is a line and a circle with s = r, the sphere is a line and a circle with s = sin θ, and the space around a star is time
// and distance together with a sphere, again with s = r.
/// <summary>The product of two manifolds, the second scaled by a function of the first.</summary>
public sealed class ProductMetric : IRiemannianMetric
{
    private readonly IRiemannianMetric _first;
    private readonly IRiemannianMetric _second;
    private readonly ISmoothFunction _scale;

    /// <summary>Makes the plain product.</summary>
    /// <param name="first">The metric of the first coordinates.</param>
    /// <param name="second">The metric of the coordinates after them.</param>
    public ProductMetric(IRiemannianMetric first, IRiemannianMetric second)
        : this(first, second, SmoothFormula.Constant(1))
    {
    }

    /// <summary>Makes a product whose second part is longer at some points of the first than at others.</summary>
    /// <param name="first">The metric of the first coordinates.</param>
    /// <param name="second">The metric of the coordinates after them.</param>
    /// <param name="scale">
    /// How many times longer the lengths of the second are, a function of the first coordinates that is nowhere 0.
    /// </param>
    public ProductMetric(IRiemannianMetric first, IRiemannianMetric second, ISmoothFunction scale)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(scale);
        (_first, _second, _scale) = (first, second, scale);
    }

    /// <inheritdoc/>
    public int Dimension => _first.Dimension + _second.Dimension;

    /// <inheritdoc/>
    public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber>
    {
        var border = _first.Dimension;

        if (first < border && second < border)
        {
            return _first.Component(first, second, point[..border]);
        }

        if (first < border || second < border)
        {
            return 0.0;
        }

        var scale = _scale.At(point[..border]);

        return scale * scale * _second.Component(first - border, second - border, point[border..]);
    }
}
