using DSAExperimentation.Domain.Mathematics.Differential;
using DSAExperimentation.Domain.Mathematics.Geometry;

namespace DSAExperimentation.Tests.Domain.Mathematics.Differential;

// On the round sphere of radius 2 at θ=1, φ=0 the Riemann tensor obeys the pair and swap
// symmetries and the algebraic Bianchi identity; the Levi-Civita connection is torsion-free and
// metric-compatible, and the scalar curvature is 2/R² = 1/2, twice the ConstantCurvatureSurface
// Gaussian curvature. Geodesics reduce to zero Christoffel on the flat plane and to meridian great
// circles on the sphere.
public sealed class RiemannianGeometryTests
{
    private static readonly RoundSphereMetric Sphere = new(2.0);
    private static readonly EuclideanRiemannianMetric Plane = new();
    private static readonly double[] Point = [1.0, 0.0];

    [Fact]
    public void SphereMetric_CurvatureSymmetriesAndBianchiHold()
    {
        var riemann = RiemannianGeometry.RiemannTensor(Sphere, Point);

        for (var first = 0; first < 2; first++)
        {
            for (var second = 0; second < 2; second++)
            {
                for (var third = 0; third < 2; third++)
                {
                    for (var fourth = 0; fourth < 2; fourth++)
                    {
                        var value = riemann[first, second, third, fourth];
                        Assert.Equal(-value, riemann[second, first, third, fourth], 5);
                        Assert.Equal(-value, riemann[first, second, fourth, third], 5);
                        Assert.Equal(value, riemann[third, fourth, first, second], 5);
                        Assert.Equal(
                            0.0,
                            value
                            + riemann[first, third, fourth, second]
                            + riemann[first, fourth, second, third],
                            5);
                    }
                }
            }
        }
    }

    [Fact]
    public void SphereMetric_IsTorsionFreeAndMetricCompatible()
    {
        Assert.True(RiemannianGeometry.IsTorsionFree(Sphere, Point));
        Assert.True(RiemannianGeometry.IsMetricCompatible(Sphere, Point));
        Assert.True(RiemannianGeometry.IsMetricCompatible(Plane, Point));
    }

    [Fact]
    public void SphereScalarCurvature_MatchesConstantCurvatureSurface()
    {
        var scalar = RiemannianGeometry.ScalarCurvature(Sphere, Point);
        var surface = ConstantCurvatureSurface.Sphere(2.0);

        Assert.Equal(0.5, scalar, 4);
        Assert.Equal(2.0 * surface.Curvature, scalar, 4);
    }

    [Fact]
    public void GeodesicEquation_ReducesToStraightLinesAndGreatCircles()
    {
        Assert.True(RiemannianGeometry.IsGeodesic(Plane, [0.0, 0.0], [2.0, 3.0], [0.0, 0.0]));
        Assert.True(RiemannianGeometry.IsGeodesic(Sphere, [Math.PI / 2.0, 0.0], [0.0, 1.0], [0.0, 0.0]));
        Assert.False(RiemannianGeometry.IsGeodesic(Sphere, [1.0, 0.0], [0.0, 1.0], [0.0, 0.0]));
    }

    [Fact]
    public void EinsteinAndWeylTensors_HaveExpectedTwoDimensionalValues()
    {
        var einstein = RiemannianGeometry.EinsteinTensor(Sphere, Point);
        var weyl = RiemannianGeometry.WeylTensor(Sphere, Point);

        for (var first = 0; first < 2; first++)
        {
            for (var second = 0; second < 2; second++)
            {
                Assert.Equal(0.0, einstein[first, second], 4);
            }
        }

        Assert.Equal(0.0, weyl[0, 1, 0, 1], 12);
    }
}
