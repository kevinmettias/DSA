using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Relations.Spaces.Manifolds;

// On the round sphere of radius 2 at θ=1, φ=0 the Riemann tensor obeys the pair and swap
// symmetries and the algebraic Bianchi identity; the Levi-Civita connection is torsion-free and
// metric-compatible, and the scalar curvature is 2/R² = 1/2, twice the ConstantCurvatureSurface
// Gaussian curvature. Geodesics reduce to zero Christoffel on the flat plane and to meridian great
// circles on the sphere.
public sealed class RiemannianCurvatureTests
{
    private static readonly RoundSphereMetric Sphere = new(2.0);
    private static readonly FlatMetric Plane = new(2);
    private static readonly ProductMetric TwoSpheres = new(new RoundSphereMetric(2.0), new RoundSphereMetric(3.0));
    private static readonly double[] Point = [1.0, 0.0];
    private static readonly double[] PointOfTwo = [1.0, 0.5, 1.2, 0.4];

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
                        Assert.Equal(-value, riemann[second, first, third, fourth], 14);
                        Assert.Equal(-value, riemann[first, second, fourth, third], 14);
                        Assert.Equal(value, riemann[third, fourth, first, second], 14);
                        Assert.Equal(
                            0.0,
                            value
                            + riemann[first, third, fourth, second]
                            + riemann[first, fourth, second, third],
                            14);
                    }
                }
            }
        }

        // R_θφθφ = R² sin²θ.
        Assert.Equal(4 * Math.Sin(1.0) * Math.Sin(1.0), riemann[0, 1, 0, 1], 14);
    }

    // Γ^θ_φφ = −sin θ cos θ and Γ^φ_θφ = Γ^φ_φθ = cot θ, whatever the radius.
    [Fact]
    public void Christoffel_OfASphere_HasTheKnownSymbols()
    {
        var gamma = RiemannianCurvature.Christoffel(Sphere, Point);
        double[] expected = [0, 0, 0, -Math.Sin(1.0) * Math.Cos(1.0), 0, 1 / Math.Tan(1.0), 1 / Math.Tan(1.0), 0];

        Assert.All(gamma.Cast<double>().Zip(expected), pair => Assert.Equal(pair.Second, pair.First, 14));
    }

    // Not one of the two, but both together, say which connection belongs to a metric. On the sphere the connection that
    // turns nothing is without torsion and does not keep the metric. On the plane one that turns every direction while it
    // is carried along the first axis keeps the metric and has torsion.
    [Fact]
    public void TheConnection_IsTheOneWithoutTorsionThatKeepsTheMetric()
    {
        var spherical = RiemannianCurvature.Christoffel(Sphere, Point);
        var still = new double[2, 2, 2];
        var turning = new double[2, 2, 2];
        (turning[0, 0, 1], turning[1, 0, 0]) = (1, -1);

        Assert.True(RiemannianCurvature.IsTorsionFree(spherical));
        Assert.True(RiemannianCurvature.IsMetricCompatible(Sphere, spherical, Point));
        Assert.True(RiemannianCurvature.IsTorsionFree(still));
        Assert.True(RiemannianCurvature.IsMetricCompatible(Plane, still, Point));
        Assert.False(RiemannianCurvature.IsMetricCompatible(Sphere, still, Point));
        Assert.True(RiemannianCurvature.IsMetricCompatible(Plane, turning, Point));
        Assert.False(RiemannianCurvature.IsTorsionFree(turning));
    }

    // A connection worked out a billionth beside the point is already noticed: nothing here is a difference of two values.
    [Fact]
    public void IsMetricCompatible_WithTheConnectionOfAPointNearBy_SeesTheDifference()
    {
        var beside = RiemannianCurvature.Christoffel(Sphere, [Point[0] + 1e-8, Point[1]]);

        Assert.False(RiemannianCurvature.IsMetricCompatible(Sphere, beside, Point));
    }

    [Fact]
    public void SphereScalarCurvature_MatchesConstantCurvatureSurface()
    {
        var scalar = RiemannianCurvature.ScalarCurvature(Sphere, Point);
        var surface = ConstantCurvatureSurface.Sphere(2.0);

        Assert.Equal(0.5, scalar, 14);
        Assert.Equal(2.0 * surface.Curvature, scalar, 14);
    }

    // Lengths in a larger unit are smaller numbers, and a sphere does not become singular by that.
    [Fact]
    public void ScalarCurvature_OfASphereMeasuredInALargeUnit_IsStillTwiceOneOverTheSquareOfItsRadius() =>
        Assert.Equal(1.0, RiemannianCurvature.ScalarCurvature(new RoundSphereMetric(1e-7), Point) / 2e14, 1e-12);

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
        Assert.All(RiemannianCurvature.EinsteinTensor(Sphere, Point).Cast<double>(), entry => Assert.Equal(0.0, entry, 14));
        Assert.All(RiemannianCurvature.WeylTensor(Sphere, Point).Cast<double>(), entry => Assert.Equal(0.0, entry));
    }

    // The conformal curvature is what is left when every trace is taken out.
    [Fact]
    public void WeylTensor_OfAProductOfSpheres_IsNotZeroAndHasNoTrace()
    {
        var weyl = RiemannianCurvature.WeylTensor(TwoSpheres, PointOfTwo);
        int[] all = [0, 1, 2, 3];

        Assert.True(weyl.Cast<double>().Max(Math.Abs) > 0.1);
        Assert.All(from second in all from fourth in all select (second, fourth), pair =>
        {
            var trace = all.Sum(index => weyl[index, pair.second, index, pair.fourth] / TwoSpheres.ValueAt(index, index, PointOfTwo));

            Assert.Equal(0.0, trace, 13);
        });
        Assert.All(from first in all from second in all from third in all from fourth in all select (first, second, third, fourth), place =>
            Assert.Equal(
                -weyl[place.first, place.second, place.third, place.fourth],
                weyl[place.second, place.first, place.third, place.fourth],
                13));
    }

    // For a product of two spheres with curvatures K and L, measured along unit vectors: (K + L)/3 in the plane of either sphere
    // and −(K + L)/6 in a plane with one direction of each.
    [Fact]
    public void WeylTensor_OfAProductOfSpheres_HasTheKnownValues()
    {
        var weyl = RiemannianCurvature.WeylTensor(TwoSpheres, PointOfTwo);
        var sum = (1 / 4.0) + (1 / 9.0);
        double Along(int first, int second) => weyl[first, second, first, second]
            / (TwoSpheres.ValueAt(first, first, PointOfTwo) * TwoSpheres.ValueAt(second, second, PointOfTwo));

        Assert.Equal(sum / 3, Along(0, 1), 13);
        Assert.Equal(sum / 3, Along(2, 3), 13);
        Assert.All(from first in (int[])[0, 1] from second in (int[])[2, 3] select Along(first, second), value => Assert.Equal(-sum / 6, value, 13));
    }

    // What the tensor is for: it is 0 for a metric that is flat but for a scale which changes from place to place. Such a
    // metric e^(2f)·δ in four dimensions has the scalar curvature −6 e^(−2f) (Δf + |∇f|²).
    [Fact]
    public void WeylTensor_OfARescaledFlatMetric_IsZeroThoughItIsCurved()
    {
        double[] point = [0.3, -0.2, 0.5, 0.1];
        var rescaled = new ConformalScaledMetric(new FlatMetric(4), default(SquareOfAScale));
        var exponent = (Math.Sin(0.3) * -0.2) + (0.5 * 0.01);
        var laplacian = (-Math.Sin(0.3) * -0.2) + (2 * 0.5);
        var gradient = Math.Pow(Math.Cos(0.3) * -0.2, 2) + Math.Pow(Math.Sin(0.3), 2) + Math.Pow(0.01, 2) + Math.Pow(2 * 0.5 * 0.1, 2);

        Assert.Equal(-6 * Math.Exp(-2 * exponent) * (laplacian + gradient), RiemannianCurvature.ScalarCurvature(rescaled, point), 12);
        Assert.All(RiemannianCurvature.WeylTensor(rescaled, point).Cast<double>(), value => Assert.Equal(0, value, 12));
        Assert.True(RiemannianCurvature.IsEinsteinDivergenceFree(rescaled, point));
    }

    // e^(2f) with f = sin(x)·y + z·w².
    private readonly struct SquareOfAScale : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> =>
            TNumber.Exp(2.0 * ((TNumber.Sin(point[0]) * point[1]) + (point[2] * point[3] * point[3])));
    }

    // The plane is a line and a circle that grows with the distance, and bending the coordinates does not bend the plane.
    [Fact]
    public void ProductMetric_OfALineAndAGrowingCircle_IsTheFlatPlane()
    {
        var polar = new ProductMetric(new FlatMetric(1), new FlatMetric(1), SmoothFormula.Variable(0));

        Assert.Equal(6.25, polar.ValueAt(1, 1, 2.5, 0.3));
        Assert.Equal(0, polar.ValueAt(0, 1, 2.5, 0.3));
        Assert.Contains(RiemannianCurvature.Christoffel(polar, [2.5, 0.3]).Cast<double>(), symbol => Math.Abs(symbol) > 0.1);
        Assert.All(RiemannianCurvature.RiemannTensor(polar, [2.5, 0.3]).Cast<double>(), entry => Assert.Equal(0, entry, 14));
    }

    // The sphere is the same product with the circle as long as sin θ says. RoundSphereMetric states what comes out of it.
    [Fact]
    public void RoundSphereMetric_IsTheProductItIsMadeOf()
    {
        var product = new ProductMetric(new FlatMetric(1), new FlatMetric(1), default(Sine));

        Assert.All((double[])[0.1, 1.0, 2.0, 3.0], angle => Assert.All(
            from first in (int[])[0, 1] from second in (int[])[0, 1] select (first, second),
            place => Assert.Equal(
                product.ValueAt(place.first, place.second, angle, 0.4),
                default(RoundSphereMetric).ValueAt(place.first, place.second, angle, 0.4),
                15)));
    }

    private readonly struct Sine : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Sin(point[0]);
    }

    // The default value of the type is the sphere of radius one, not one of radius 0 on which every distance is 0.
    [Fact]
    public void RoundSphereMetric_ByDefault_IsTheSphereOfRadiusOne()
    {
        Assert.Equal(1, default(RoundSphereMetric).ValueAt(0, 0, Math.PI / 3, 0.4));
        Assert.Equal(0.75, default(RoundSphereMetric).ValueAt(1, 1, Math.PI / 3, 0.4), 1e-15);
        Assert.Equal(2, RiemannianCurvature.ScalarCurvature(default(RoundSphereMetric), [Math.PI / 3, 0.4]), 14);
    }

    // The metrics of a plane, of a spacetime and of one whose coordinates are not at right angles.
    [Fact]
    public void Inner_AddsTheProductsThatTheComponentsWeigh()
    {
        Assert.Equal(11, Plane.Inner([0, 0], [1, 2], [3, 4]));
        Assert.Equal(-3 + 8 + 15, new FlatMetric(2, 1).Inner([0, 0, 0], [1, 2, 3], [3, 4, 5]));
        Assert.Equal((1 * 3) + (0.5 * ((1 * 4) + (2 * 3))) + (2 * 4), default(Oblique).Inner([0, 0], [1, 2], [3, 4]));
        Assert.Throws<ArgumentException>(() => Plane.Inner([0, 0], [1], [3, 4]));
    }

    private readonly struct Oblique : IRiemannianMetric
    {
        public int Dimension => 2;

        public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => first == second ? 1.0 : 0.5;
    }

    [Fact]
    public void Curvature_WhereTheMetricGivesNone_IsRefused()
    {
        Assert.Throws<InvalidOperationException>(() => RiemannianCurvature.ScalarCurvature(Sphere, [0.0, 0.0]));
        Assert.Throws<ArgumentException>(() => RiemannianCurvature.ScalarCurvature(Sphere, [1.0]));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            RiemannianCurvature.ScalarCurvature(new ConformalScaledMetric(Plane, SmoothFormula.Constant(0)), Point));
        Assert.Throws<ArgumentOutOfRangeException>(() => new FlatMetric(0));
    }
}
