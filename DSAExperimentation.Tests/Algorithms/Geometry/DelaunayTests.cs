using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Algorithms.Geometry;

// The four sites (0,0),(4,0),(0,4),(1,1) have the three empty-circumcircle Delaunay triangles
// {0,1,3}, {1,2,3} and {0,2,3}.
public sealed class DelaunayTests
{
    private static readonly PlanarPoint[] Points =
    [
        new(0, 0),
        new(4, 0),
        new(0, 4),
        new(1, 1),
    ];

    [Fact]
    public void Delaunay_FindsTheThreeTriangles()
    {
        var triangles = Delaunay.Triangulate(Points);
        var actual = triangles
            .Select(triangle => string.Join(",", triangle.SortedVertices()))
            .Order()
            .ToArray();

        Assert.Equal(["0,1,3", "0,2,3", "1,2,3"], actual);
    }

    [Fact]
    public void VoronoiNearestSite_MatchesClosestPoint()
    {
        Assert.Equal(3, Delaunay.NearestSite(Points, new PlanarPoint(1.2, 1.1)));
        Assert.Equal(0, Delaunay.NearestSite(Points, new PlanarPoint(0.1, 0.1)));
    }

    // Four sites on one circle have two triangulations, and all four triples have an empty circle.
    [Fact]
    public void Delaunay_CutsASquareIntoTwoTriangles()
    {
        PlanarPoint[] square = [new(0, 0), new(1, 0), new(1, 1), new(0, 1)];
        var triangles = Delaunay.Triangulate(square);

        Assert.Equal(2, triangles.Count);
        Assert.Equal(1.0, triangles.Sum(triangle => Area(square, triangle)), 1e-12);
    }

    // The nine points of a grid: 2n − 2 − h triangles for n points of which h are on the hull, that cover the hull once.
    [Fact]
    public void Delaunay_CoversAGridOnce()
    {
        PlanarPoint[] grid = [.. from x in Enumerable.Range(0, 3) from y in Enumerable.Range(0, 3) select new PlanarPoint(x, y)];
        var triangles = Delaunay.Triangulate(grid);

        Assert.Equal(8, triangles.Count);
        Assert.All(triangles, triangle => Assert.Equal(0.5, Area(grid, triangle), 1e-12));
    }

    // The same sites in other units, near and far, have the same triangles.
    [Theory]
    [InlineData(1e-7, 0.0)]
    [InlineData(1e-150, 0.0)]
    [InlineData(1e6, 0.0)]
    [InlineData(1.0, 1048576.0)]
    public void Delaunay_DoesNotDependOnTheUnitOrTheOrigin(double unit, double shift)
    {
        var moved = Points.Select(point => new PlanarPoint((point.X * unit) + shift, (point.Y * unit) + shift)).ToArray();

        Assert.Equal(
            Delaunay.Triangulate(Points).Select(triangle => string.Join(",", triangle.SortedVertices())).Order(),
            Delaunay.Triangulate(moved).Select(triangle => string.Join(",", triangle.SortedVertices())).Order());
    }

    private static double Area(PlanarPoint[] points, Triangle triangle)
    {
        var (first, second, third) = (points[triangle.A], points[triangle.B], points[triangle.C]);
        return (((second.X - first.X) * (third.Y - first.Y)) - ((second.Y - first.Y) * (third.X - first.X))) / 2.0;
    }
}
