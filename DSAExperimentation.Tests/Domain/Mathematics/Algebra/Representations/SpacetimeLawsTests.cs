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
}
