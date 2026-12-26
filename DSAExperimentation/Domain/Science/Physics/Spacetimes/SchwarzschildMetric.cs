using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Domain.Science.Physics.Spacetimes;

// Time and distance alone, −f dt² + dr²/f with f = 1 − R/r, and at each distance a sphere of radius r. That it holds no
// matter is not put in anywhere: it comes out of the curvature.
/// <summary>The empty spacetime around a body that does not turn, in the coordinates (t, r, θ, φ) with c = 1.</summary>
/// <param name="schwarzschildRadius">The radius R from which light no longer gets away.</param>
public sealed class SchwarzschildMetric(double schwarzschildRadius) : IRiemannianMetric
{
    private readonly ProductMetric _metric =
        new(new TimeAndDistance(schwarzschildRadius), default(RoundSphereMetric), SmoothFormula.Variable(1));

    /// <inheritdoc/>
    public int Dimension => _metric.Dimension;

    /// <inheritdoc/>
    public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber> => _metric.Component(first, second, point);

    private sealed class TimeAndDistance(double radius) : IRiemannianMetric
    {
        private readonly double _radius = radius >= 0 ? radius : throw new ArgumentOutOfRangeException(nameof(radius));

        public int Dimension => 2;

        public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber>
        {
            var share = 1.0 - (_radius / point[1]);

            return first != second ? 0.0 : first == 0 ? -share : 1.0 / share;
        }
    }
}
