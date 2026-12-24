using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SpacetimeLawsTests
{
    private const double Radius = 2.0;

    private static readonly StaticSphereSpacetimeMetric Sphere = new(Radius);

    // In flat spacetime free fall is a straight line at constant speed, and not an accelerated or a curved one.
    [Fact]
    public void FlatSpacetime_LetsOnlyStraightLinesFall()
    {
        Assert.True(SpacetimeLaws.IsFreeFall(new MinkowskiMetric(), s => [2 * s, 1 + (0.5 * s), -s], 0.7));
        Assert.False(SpacetimeLaws.IsFreeFall(new MinkowskiMetric(), s => [s, s * s, 0], 0.7));
        Assert.False(SpacetimeLaws.IsFreeFall(new MinkowskiMetric(), s => [s, Math.Cos(s), Math.Sin(s)], 0.7));
    }

    // On the sphere it is a great circle, also a tilted one whose coordinates both change, and not a circle of latitude.
    [Fact]
    public void SphericalSpacetime_LetsOnlyGreatCirclesFall()
    {
        const double Tilt = 0.7;

        Assert.True(SpacetimeLaws.IsFreeFall(
            Sphere,
            s =>
            [
                3 * s,
                Math.Acos(Math.Sin(Tilt) * Math.Sin(s)),
                Math.Atan2(Math.Cos(Tilt) * Math.Sin(s), Math.Cos(s)),
            ],
            0.4));
        Assert.True(SpacetimeLaws.IsFreeFall(Sphere, s => [s, Math.PI / 2, s], 0.4));
        Assert.False(SpacetimeLaws.IsFreeFall(Sphere, s => [s, 1.0, s], 0.4));
    }

    // Empty flat space holds nothing. A static sphere of radius r has scalar curvature 2/r², so it needs the energy
    // density 1/(8πr²) and no pressure along the sphere.
    [Fact]
    public void EinsteinEquation_GivesTheMatterOfAGeometry()
    {
        var empty = SpacetimeLaws.StressEnergy(new MinkowskiMetric(), [0, 0.5, 0.5]);
        var sphere = SpacetimeLaws.StressEnergy(Sphere, [0, 1.0, 0]);

        for (var row = 0; row < 3; row++)
        {
            for (var column = 0; column < 3; column++)
            {
                Assert.Equal(0, empty[row, column], 6);
                Assert.Equal(
                    row == 0 && column == 0 ? 1 / (8 * Math.PI * Radius * Radius) : 0, sphere[row, column], 4);
            }
        }
    }

    [Fact]
    public void Energy_IsConserved() => Assert.True(SpacetimeLaws.ConservesEnergy(Sphere, [0, 1.0, 0], 1e-2));

    // Einstein's tensor of any metric has no divergence, so neither a small sphere nor a point near its pole breaks it.
    [Theory]
    [InlineData(0.1, 0.5)]
    [InlineData(0.01, 1.0)]
    [InlineData(100.0, 1.0)]
    [InlineData(1.0, 0.1)]
    public void Energy_IsConservedOnEverySphere(double radius, double polarAngle) =>
        Assert.True(SpacetimeLaws.ConservesEnergy(new StaticSphereSpacetimeMetric(radius), [0, polarAngle, 0]));

    // How fast the parameter runs along a path does not decide whether the path is in free fall.
    [Theory]
    [InlineData(0.1)]
    [InlineData(5.0)]
    public void FreeFall_DoesNotDependOnTheUnitOfTheParameter(double speed)
    {
        const double Tilt = 0.7;

        Assert.True(SpacetimeLaws.IsFreeFall(
            Sphere,
            s =>
            [
                3 * speed * s,
                Math.Acos(Math.Sin(Tilt) * Math.Sin(speed * s)),
                Math.Atan2(Math.Cos(Tilt) * Math.Sin(speed * s), Math.Cos(speed * s)),
            ],
            0.4 / speed));
        Assert.False(SpacetimeLaws.IsFreeFall(Sphere, s => [speed * s, 1.0, speed * s], 0.4));
    }

    [Fact]
    public void ASlightAcceleration_IsNotFreeFall() =>
        Assert.False(SpacetimeLaws.IsFreeFall(new MinkowskiMetric(), s => [s, 4e-6 * s * s, 0], 0.7));

    // The default value of the type is the sphere of radius one, not one of radius 0 whose space part vanishes.
    [Fact]
    public void StaticSphereSpacetimeMetric_ByDefault_IsTheSphereOfRadiusOne()
    {
        double[] point = [1.2, Math.PI / 3, 0.4];

        Assert.Equal(-1, default(StaticSphereSpacetimeMetric).Component(0, 0, point));
        Assert.Equal(1, default(StaticSphereSpacetimeMetric).Component(1, 1, point));
        Assert.Equal(0.75, default(StaticSphereSpacetimeMetric).Component(2, 2, point), 1e-15);
    }
}
