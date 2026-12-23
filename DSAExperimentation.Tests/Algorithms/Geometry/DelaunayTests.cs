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
}
