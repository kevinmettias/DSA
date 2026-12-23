using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// W24: Bézier/de Casteljau and Bernstein evaluation with the control-polygon hull property, B-spline
// endpoint/interior behaviour, Catmull-Clark and Loop subdivision stencils, barycentric coordinates,
// signed distance fields, and marching cubes on a small scalar grid.
public sealed class W24CurveSurfaceTests
{
    [Fact]
    public void Bezier_DeCasteljauAgreesWithBernsteinAndStaysInControlHull()
    {
        PlanarPoint[] curve = [new(0, 0), new(2, 4), new(6, 4), new(8, 0)];

        Assert.Equal(new PlanarPoint(0, 0), BezierCurve.Evaluate(curve, 0.0));
        Assert.Equal(new PlanarPoint(8, 0), BezierCurve.Evaluate(curve, 1.0));
        AssertPlanarPoint(new PlanarPoint(4, 3), BezierCurve.Evaluate(curve, 0.5));
        AssertPlanarPoint(new PlanarPoint(4, 3), BezierCurve.EvaluateByBernstein(curve, 0.5));
        Assert.Equal(1.0, BezierCurve.BernsteinBasis(4, 0.3).Sum(), 10);

        (int X, int Y)[] controls = [(0, 0), (4000, 8000), (8000, 8000), (12000, 0)];
        PlanarPoint[] hullControls = [new(0, 0), new(4000, 8000), new(8000, 8000), new(12000, 0)];
        var expectedHull = ConvexHull.Corners(controls);

        foreach (var t in new[] { 0.25, 0.5, 0.75 })
        {
            var sample = BezierCurve.Evaluate(hullControls, t);
            Assert.True(sample.X >= 0 && sample.X <= 12000 && sample.Y >= 0 && sample.Y <= 8000);
            (int X, int Y)[] augmented = [.. controls, ((int)Math.Round(sample.X), (int)Math.Round(sample.Y))];
            Assert.Equal(expectedHull, ConvexHull.Corners(augmented));
        }
    }

    [Fact]
    public void BSpline_ClampedCurveInterpolatesEndpointsAndMidpoint()
    {
        PlanarPoint[] controlPoints = [new(0, 0), new(1, 1), new(2, 0)];

        AssertPlanarPoint(new PlanarPoint(0, 0), BSplineCurve.Evaluate(controlPoints, 2, 0.0));
        AssertPlanarPoint(new PlanarPoint(2, 0), BSplineCurve.Evaluate(controlPoints, 2, 1.0));
        AssertPlanarPoint(new PlanarPoint(1, 0.5), BSplineCurve.Evaluate(controlPoints, 2, 0.5));
    }

    [Fact]
    public void CatmullClark_AppliesTheSubdivisionStencilToACube()
    {
        Point3[] vertices =
        [
            new(-1, -1, -1), new(1, -1, -1), new(1, 1, -1), new(-1, 1, -1),
            new(-1, -1, 1), new(1, -1, 1), new(1, 1, 1), new(-1, 1, 1),
        ];
        (int A, int B, int C, int D)[] faces =
        [
            (0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7),
        ];

        var refined = CatmullClark.Subdivide(new QuadMesh(vertices, faces));

        Assert.Equal(26, refined.Vertices.Count);
        Assert.Equal(24, refined.Faces.Count);
        AssertPoint(new Point3(-5.0 / 9.0, -5.0 / 9.0, -5.0 / 9.0), refined.Vertices[0]);
        Assert.Contains(refined.Vertices, point => Approximately(point, new Point3(1, 0, 0)));
        Assert.Contains(refined.Vertices, point => Approximately(point, new Point3(0.75, 0.75, 0)));
    }

    [Fact]
    public void Loop_AppliesTheSubdivisionStencilToATetrahedron()
    {
        Point3[] vertices =
        [
            new(1, 1, 1), new(1, -1, -1), new(-1, 1, -1), new(-1, -1, 1),
        ];
        (int A, int B, int C)[] faces =
        [
            (0, 1, 2), (0, 3, 1), (1, 3, 2), (2, 3, 0),
        ];

        var refined = LoopSubdivision.Subdivide(new TriangleMesh(vertices, faces));

        Assert.Equal(10, refined.Vertices.Count);
        Assert.Equal(16, refined.Faces.Count);
        AssertPoint(new Point3(0.25, 0.25, 0.25), refined.Vertices[0]);
        Assert.Contains(refined.Vertices, point => Approximately(point, new Point3(0.5, 0, 0)));
    }

    [Fact]
    public void Barycentric_CoordinatesSumToOneAndReproduceCorners()
    {
        PlanarPoint a = new(0, 0);
        PlanarPoint b = new(1, 0);
        PlanarPoint c = new(0, 1);
        var point = new PlanarPoint(0.25, 0.25);
        var weights = BarycentricCoordinates.Coordinates(a, b, c, point);

        Assert.Equal(1.0, weights.A + weights.B + weights.C, 10);
        AssertPlanarPoint(point, BarycentricCoordinates.Reconstruct(a, b, c, weights));
        Assert.Equal((1.0, 0.0, 0.0), BarycentricCoordinates.Coordinates(a, b, c, a));
        Assert.Equal((0.0, 1.0, 0.0), BarycentricCoordinates.Coordinates(a, b, c, b));
        Assert.Equal((0.0, 0.0, 1.0), BarycentricCoordinates.Coordinates(a, b, c, c));
    }

    [Fact]
    public void SignedDistance_AndMarchingCubes_ExtractAPlaneAndASphere()
    {
        Assert.Equal(-1.0, ImplicitSurface.Sphere(new Point3(0, 0, 0), new Point3(0, 0, 0), 1.0), 10);
        Assert.Equal(0.0, ImplicitSurface.Sphere(new Point3(1, 0, 0), new Point3(0, 0, 0), 1.0), 10);
        Assert.True(ImplicitSurface.Sphere(new Point3(2, 0, 0), new Point3(0, 0, 0), 1.0) > 0);

        var plane = MarchingCubes.Extract((x, y, z) => x - 0.5, 2, 2, 2);

        Assert.Equal(4, plane.Vertices.Count);
        Assert.Equal(2, plane.Triangles.Count);
        Assert.All(plane.Vertices, vertex => Assert.Equal(0.5, vertex.X, 10));
        Assert.All(plane.Triangles, triangle => Assert.InRange(triangle.A, 0, plane.Vertices.Count - 1));

        var sphere = MarchingCubes.Extract(
            ImplicitSurface.SphereField(new Point3(1, 1, 1), 1.1),
            3,
            3,
            3);

        Assert.True(sphere.Triangles.Count > 0);
        Assert.All(sphere.Triangles, triangle =>
        {
            Assert.InRange(triangle.A, 0, sphere.Vertices.Count - 1);
            Assert.InRange(triangle.B, 0, sphere.Vertices.Count - 1);
            Assert.InRange(triangle.C, 0, sphere.Vertices.Count - 1);
        });
        Assert.All(sphere.Vertices, vertex =>
            Assert.InRange(ImplicitSurface.Sphere(vertex, new Point3(1, 1, 1), 1.1), -0.35, 0.35));
    }

    private static void AssertPlanarPoint(PlanarPoint expected, PlanarPoint actual)
    {
        Assert.Equal(expected.X, actual.X, 9);
        Assert.Equal(expected.Y, actual.Y, 9);
    }

    private static void AssertPoint(Point3 expected, Point3 actual) =>
        Assert.True(Approximately(expected, actual), $"Expected {expected}, got {actual}.");

    private static bool Approximately(Point3 left, Point3 right) =>
        Math.Abs(left.X - right.X) < 1e-9
        && Math.Abs(left.Y - right.Y) < 1e-9
        && Math.Abs(left.Z - right.Z) < 1e-9;
}
