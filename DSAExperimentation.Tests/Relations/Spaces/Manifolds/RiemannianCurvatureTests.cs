using DSAExperimentation.Relations.Spaces.Manifolds;

namespace DSAExperimentation.Tests.Relations.Spaces.Manifolds;

// On the round sphere of radius 2 at θ=1, φ=0 the Riemann tensor obeys the pair and swap
// symmetries and the algebraic Bianchi identity; the Levi-Civita connection is torsion-free and
// metric-compatible, and the scalar curvature is 2/R² = 1/2, twice the ConstantCurvatureSurface
// Gaussian curvature. Geodesics reduce to zero Christoffel on the flat plane and to meridian great
// circles on the sphere.
public sealed class RiemannianCurvatureTests
{
    private static readonly RoundSphereMetric Sphere = new(2.0);
    private static readonly EuclideanRiemannianMetric Plane = new();
    private static readonly double[] Point = [1.0, 0.0];

    [Fact]
    public void SphereMetric_CurvatureSymmetriesAndBianchiHold()
    {
        var riemann = RiemannianCurvature.RiemannTensor(Sphere, Point);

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
        Assert.True(RiemannianCurvature.IsTorsionFree(Sphere, Point));
        Assert.True(RiemannianCurvature.IsMetricCompatible(Sphere, Point));
        Assert.True(RiemannianCurvature.IsMetricCompatible(Plane, Point));
    }

    [Fact]
    public void SphereScalarCurvature_MatchesConstantCurvatureSurface()
    {
        var scalar = RiemannianCurvature.ScalarCurvature(Sphere, Point);
        var surface = ConstantCurvatureSurface.Sphere(2.0);

        Assert.Equal(0.5, scalar, 4);
        Assert.Equal(2.0 * surface.Curvature, scalar, 4);
    }

    // Lengths in a larger unit are smaller numbers, and a sphere does not become singular by that.
    [Fact]
    public void ScalarCurvature_OfASphereMeasuredInALargeUnit_IsStillTwiceOneOverTheSquareOfItsRadius() =>
        Assert.Equal(1.0, RiemannianCurvature.ScalarCurvature(new RoundSphereMetric(1e-7), Point) / 2e14, 1e-4);

    [Fact]
    public void GeodesicEquation_ReducesToStraightLinesAndGreatCircles()
    {
        Assert.True(RiemannianCurvature.IsGeodesic(Plane, [0.0, 0.0], [2.0, 3.0], [0.0, 0.0]));
        Assert.True(RiemannianCurvature.IsGeodesic(Sphere, [Math.PI / 2.0, 0.0], [0.0, 1.0], [0.0, 0.0]));
        Assert.False(RiemannianCurvature.IsGeodesic(Sphere, [1.0, 0.0], [0.0, 1.0], [0.0, 0.0]));
    }

    [Fact]
    public void EinsteinAndWeylTensors_HaveExpectedTwoDimensionalValues()
    {
        var einstein = RiemannianCurvature.EinsteinTensor(Sphere, Point);
        var weyl = RiemannianCurvature.WeylTensor(Sphere, Point);

        for (var first = 0; first < 2; first++)
        {
            for (var second = 0; second < 2; second++)
            {
                Assert.Equal(0.0, einstein[first, second], 4);
            }
        }

        Assert.Equal(0.0, weyl[0, 1, 0, 1], 12);
    }

    [Fact]
    public void FourDimensionalProductSphere_HasNonzeroTraceFreeWeylTensor()
    {
        var metric = new ProductSphereMetric(2.0, 3.0);
        double[] point = [1.0, 0.5, 1.2, 0.4];
        var weyl = RiemannianCurvature.WeylTensor(metric, point);

        var maximum = 0.0;
        for (var first = 0; first < 4; first++)
        {
            for (var second = 0; second < 4; second++)
            {
                for (var third = 0; third < 4; third++)
                {
                    for (var fourth = 0; fourth < 4; fourth++)
                    {
                        maximum = Math.Max(maximum, Math.Abs(weyl[first, second, third, fourth]));
                        Assert.Equal(
                            -weyl[first, second, third, fourth],
                            weyl[second, first, third, fourth],
                            4);
                    }
                }
            }
        }

        Assert.True(maximum > 1e-4);

        var inverse = new double[4, 4];
        for (var index = 0; index < 4; index++)
        {
            inverse[index, index] = 1.0 / metric.Component(index, index, point);
        }

        for (var second = 0; second < 4; second++)
        {
            for (var fourth = 0; fourth < 4; fourth++)
            {
                var trace = 0.0;
                for (var upper = 0; upper < 4; upper++)
                {
                    for (var lower = 0; lower < 4; lower++)
                    {
                        trace += inverse[upper, lower] * weyl[upper, second, lower, fourth];
                    }
                }

                Assert.Equal(0.0, trace, 4);
            }
        }
    }

    private readonly struct ProductSphereMetric(double firstRadius, double secondRadius) : IRiemannianMetric
    {
        public IManifold UnderlyingManifold => new EuclideanManifold(4);

        public int Dimension => 4;

        public double Component(int first, int second, double[] point)
        {
            if (first != second)
            {
                return 0.0;
            }

            return first switch
            {
                0 => firstRadius * firstRadius,
                1 => firstRadius * firstRadius * Math.Sin(point[0]) * Math.Sin(point[0]),
                2 => secondRadius * secondRadius,
                3 => secondRadius * secondRadius * Math.Sin(point[2]) * Math.Sin(point[2]),
                _ => 0.0,
            };
        }

        public double Derivative(int first, int second, int direction, double[] point)
        {
            if (first == 1 && second == 1 && direction == 0)
            {
                return 2.0 * firstRadius * firstRadius * Math.Sin(point[0]) * Math.Cos(point[0]);
            }

            if (first == 3 && second == 3 && direction == 2)
            {
                return 2.0 * secondRadius * secondRadius * Math.Sin(point[2]) * Math.Cos(point[2]);
            }

            return 0.0;
        }
    }

    [Fact]
    public void AMetricWhoseDerivativeIsWrong_IsNotCompatibleWithItsConnection()
    {
        Assert.True(RiemannianCurvature.IsMetricCompatible(new Stretched(2.0), [1.5, 0.3]));
        Assert.False(RiemannianCurvature.IsMetricCompatible(new Stretched(1.9), [1.5, 0.3]));
    }

    // ds² = x² dx² + dy², whose first component has the derivative 2x.
    private sealed class Stretched(double slope) : IRiemannianMetric
    {
        public IManifold UnderlyingManifold => new EuclideanManifold(2);

        public int Dimension => 2;

        public double Component(int first, int second, double[] point) => (first, second) switch
        {
            (0, 0) => point[0] * point[0],
            (1, 1) => 1.0,
            _ => 0.0,
        };

        public double Derivative(int first, int second, int direction, double[] point) =>
            (first, second, direction) == (0, 0, 0) ? slope * point[0] : 0.0;
    }

    // For a product of two spheres with curvatures K and L, measured along unit vectors: (K + L)/3 in the plane of either sphere
    // and −(K + L)/6 in a plane with one direction of each.
    [Fact]
    public void WeylTensor_OfAProductOfSpheres_HasTheKnownValues()
    {
        var metric = new ProductSphereMetric(2.0, 3.0);
        double[] point = [1.0, 0.5, 1.2, 0.4];
        var weyl = RiemannianCurvature.WeylTensor(metric, point);
        var sum = (1 / 4.0) + (1 / 9.0);
        double Along(int first, int second) => weyl[first, second, first, second]
            / (metric.Component(first, first, point) * metric.Component(second, second, point));

        Assert.Equal(sum / 3, Along(0, 1), 5);
        Assert.Equal(sum / 3, Along(2, 3), 5);
        Assert.All(from first in (int[])[0, 1] from second in (int[])[2, 3] select Along(first, second), value => Assert.Equal(-sum / 6, value, 5));
    }

    // What the tensor is for: it is 0 for a metric that is flat but for a scale which changes from place to place.
    [Fact]
    public void WeylTensor_OfARescaledFlatMetric_IsZeroThoughItIsCurved()
    {
        double[] point = [0.3, -0.2, 0.5, 0.1];

        Assert.True(Math.Abs(RiemannianCurvature.ScalarCurvature(new Rescaled(), point)) > 0.1);
        Assert.All(RiemannianCurvature.WeylTensor(new Rescaled(), point).Cast<double>(), value => Assert.Equal(0, value, 5));
    }

    // e^(2f) times the flat metric with f = sin(x)·y + z·w².
    private sealed class Rescaled : IRiemannianMetric
    {
        public IManifold UnderlyingManifold => new EuclideanManifold(4);

        public int Dimension => 4;

        public double Component(int first, int second, double[] point) =>
            first == second ? Math.Exp(2 * ((Math.Sin(point[0]) * point[1]) + (point[2] * point[3] * point[3]))) : 0;

        public double Derivative(int first, int second, int direction, double[] point) => 2 * Component(first, second, point) * direction switch
        {
            0 => Math.Cos(point[0]) * point[1],
            1 => Math.Sin(point[0]),
            2 => point[3] * point[3],
            _ => 2 * point[2] * point[3],
        };
    }

    // The default value of the type is the sphere of radius one, not one of radius 0 on which every distance is 0.
    [Fact]
    public void RoundSphereMetric_ByDefault_IsTheSphereOfRadiusOne()
    {
        double[] point = [Math.PI / 3, 0.4];

        Assert.Equal(1, default(RoundSphereMetric).Component(0, 0, point));
        Assert.Equal(0.75, default(RoundSphereMetric).Component(1, 1, point), 1e-15);
        Assert.Equal(new RoundSphereMetric(1).Derivative(1, 1, 0, point), default(RoundSphereMetric).Derivative(1, 1, 0, point));
    }
}
