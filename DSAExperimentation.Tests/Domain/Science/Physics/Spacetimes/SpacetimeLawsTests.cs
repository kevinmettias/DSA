using DSAExperimentation.Domain.Science.Physics.Spacetimes;
using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;
using DSAExperimentation.Values.Quantities;
using static DSAExperimentation.Domain.Science.Quantities.Units;

namespace DSAExperimentation.Tests.Domain.Science.Physics.Spacetimes;

public sealed class SpacetimeLawsTests
{
    private const double Radius = 2.0;

    private static readonly IRiemannianMetric Flat = StaticSpacetimes.Flat(2);
    private static readonly IRiemannianMetric Sphere = StaticSpacetimes.Of(new RoundSphereMetric(Radius));
    private static readonly SmoothFormula Parameter = SmoothFormula.Variable(0);

    // In flat spacetime free fall is a straight line at constant speed, and not an accelerated or a curved one.
    [Fact]
    public void FlatSpacetime_LetsOnlyStraightLinesFall()
    {
        Assert.True(SpacetimeLaws.IsFreeFall(Flat, [new Line(2, 0), new Line(0.5, 1), new Line(-1, 0)], 0.7));
        Assert.False(SpacetimeLaws.IsFreeFall(
            Flat, [Parameter, new SmoothFormula(Parameter.Expression * Parameter.Expression), new Line(0, 0)], 0.7));
        Assert.False(SpacetimeLaws.IsFreeFall(Flat, [Parameter, new Circle(0), new Circle(1)], 0.7));
    }

    // On the sphere it is a great circle, also a tilted one whose coordinates both change, and not a circle of latitude.
    // How fast the parameter runs along the path does not decide it.
    [Theory]
    [InlineData(0.1)]
    [InlineData(1.0)]
    [InlineData(5.0)]
    public void SphericalSpacetime_LetsOnlyGreatCirclesFall(double speed)
    {
        const double Tilt = 0.7;

        Assert.True(SpacetimeLaws.IsFreeFall(
            Sphere, [new Line(3 * speed, 0), new TiltedCircle(Tilt, speed, 0), new TiltedCircle(Tilt, speed, 1)], 0.4 / speed));
        Assert.True(SpacetimeLaws.IsFreeFall(Sphere, [new Line(speed, 0), new Line(0, Math.PI / 2), new Line(speed, 0)], 0.4));
        Assert.False(SpacetimeLaws.IsFreeFall(Sphere, [new Line(speed, 0), new Line(0, 1.0), new Line(speed, 0)], 0.4));
    }

    // Empty flat space holds nothing. A static sphere of radius r has scalar curvature 2/r², so it needs the energy
    // density 1/(8πr²) and no pressure along the sphere.
    [Fact]
    public void EinsteinEquation_GivesTheMatterOfAGeometry()
    {
        var empty = SpacetimeLaws.StressEnergy(Flat, [0, 0.5, 0.5]);
        var sphere = SpacetimeLaws.StressEnergy(Sphere, [0, 1.0, 0]);

        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                Assert.Equal(0, empty[row, column]);
                Assert.Equal(
                    row == 0 && column == 0 ? 1 / (8 * Math.PI * Radius * Radius) : 0, sphere[row, column], 14);
            }
        }
    }

    // Einstein's tensor of any metric has no divergence, so neither a small sphere nor a point near its pole breaks it.
    [Theory]
    [InlineData(2.0, 1.0)]
    [InlineData(0.1, 0.5)]
    [InlineData(0.01, 1.0)]
    [InlineData(100.0, 1.0)]
    [InlineData(1.0, 0.1)]
    public void Energy_IsConservedOnEverySphere(double radius, double polarAngle) =>
        Assert.True(SpacetimeLaws.ConservesEnergy(StaticSpacetimes.Of(new RoundSphereMetric(radius)), [0, polarAngle, 0]));

    [Theory]
    [InlineData(4e-6)]
    [InlineData(1e-8)]
    public void ASlightAcceleration_IsNotFreeFall(double acceleration) =>
        Assert.False(SpacetimeLaws.IsFreeFall(Flat, [Parameter, new Parabola(acceleration), new Line(0, 0)], 0.7));

    // The space around a body holds no matter, though it is curved: R_abcd R^abcd = 12 R²/r⁶.
    [Theory]
    [InlineData(1.0, 1.5)]
    [InlineData(1.0, 6.0)]
    [InlineData(3.0, 40.0)]
    public void Schwarzschild_IsEmptyAndCurved(double radius, double distance)
    {
        var metric = new SchwarzschildMetric(radius);
        double[] point = [0, distance, 1.1, 0.3];
        var riemann = RiemannianCurvature.RiemannTensor(metric, point);
        int[] all = [0, 1, 2, 3];
        var squared = (from a in all
                       from b in all
                       from c in all
                       from d in all
                       select riemann[a, b, c, d] * riemann[a, b, c, d]
                           / (metric.ValueAt(a, a, point) * metric.ValueAt(b, b, point) * metric.ValueAt(c, c, point) * metric.ValueAt(d, d, point))).Sum();

        Assert.All(SpacetimeLaws.StressEnergy(metric, point).Cast<double>(), entry => Assert.Equal(0, entry, 13));
        Assert.Equal(1, squared / (12 * radius * radius / Math.Pow(distance, 6)), 12);
        Assert.True(SpacetimeLaws.ConservesEnergy(metric, point));
    }

    // A clock at rest there runs as slowly as the closed formula says, whose square is −g_tt.
    [Fact]
    public void Schwarzschild_SlowsClocksAsMuchAsTheFormulaSays()
    {
        var slowness = SchwarzschildGeometry.GravitationalTimeDilationFactor(6.0 * Metre, Metre);

        Assert.Equal(-slowness * slowness, new SchwarzschildMetric(1.0).ValueAt(0, 0, 0, 6.0, 1.1, 0.3), 15);
    }

    // Kepler's third law stays true for circles: seen from far away, ω² = M/r³ with M = R/2.
    [Fact]
    public void Schwarzschild_LetsCirclesFallAtKeplersSpeedOnly()
    {
        var metric = new SchwarzschildMetric(1.0);
        var kepler = Math.Sqrt(0.5 / Math.Pow(6.0, 3));
        ISmoothFunction[] Orbit(double speed) => [Parameter, new Line(0, 6.0), new Line(0, Math.PI / 2), new Line(speed, 0)];

        Assert.True(SpacetimeLaws.IsFreeFall(metric, Orbit(kepler), 0.4));
        Assert.True(SpacetimeLaws.IsFreeFall(metric, Orbit(-kepler), 0.4));
        Assert.False(SpacetimeLaws.IsFreeFall(metric, Orbit(1.0001 * kepler), 0.4));
    }

    // slope·s + start.
    private sealed class Line(double slope, double start) : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => (slope * point[0]) + start;
    }

    private sealed class Parabola(double factor) : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => factor * point[0] * point[0];
    }

    private sealed class Circle(int coordinate) : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => coordinate == 0 ? TNumber.Cos(point[0]) : TNumber.Sin(point[0]);
    }

    // The polar angle and the longitude of a great circle whose plane is tilted: cos θ = sin(tilt)·sin s, and
    // φ = atan2(cos(tilt)·sin s, cos s).
    private sealed class TiltedCircle(double tilt, double speed, int coordinate) : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber>
        {
            var along = speed * point[0];

            if (coordinate == 1)
            {
                return TNumber.Atan2(Math.Cos(tilt) * TNumber.Sin(along), TNumber.Cos(along));
            }

            var height = Math.Sin(tilt) * TNumber.Sin(along);

            return TNumber.Atan2(TNumber.Sqrt(1.0 - (height * height)), height);
        }
    }
}
