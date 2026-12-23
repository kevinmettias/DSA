using DSAExperimentation.Algorithms.Geometry;
using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

// The four sites (0,0),(4,0),(0,4),(1,1) have the three empty-circumcircle Delaunay triangles
// {0,1,3}, {1,2,3} and {0,2,3}; the tetrahedron face lattice has Euler characteristic 2 and its
// inclusion order is a partial order; Z^2 satisfies the abelian group laws.
public sealed class DiscreteGeometryTests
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

    [Fact]
    public void TetrahedronFaceLattice_HasEulerCharacteristicTwo()
    {
        var tetrahedron = Tetrahedron();
        Assert.Equal(2, tetrahedron.EulerCharacteristic());

        var faces = tetrahedron.Faces;

        foreach (var left in faces)
        {
            Assert.True(FaceInclusionOrder.LessThanOrEqual(left, left));

            foreach (var middle in faces)
            {
                foreach (var right in faces)
                {
                    if (FaceInclusionOrder.LessThanOrEqual(left, middle)
                        && FaceInclusionOrder.LessThanOrEqual(middle, right))
                    {
                        Assert.True(FaceInclusionOrder.LessThanOrEqual(left, right));
                    }
                }
            }
        }
    }

    [Fact]
    public void IntegerLattice2_SatisfiesAbelianGroupLaws()
    {
        (int X, int Y) value = (2, -3);
        (int X, int Y) other = (-1, 5);

        Assert.Equal(value, IntegerLattice2.Combine(value, IntegerLattice2.Identity));
        Assert.Equal(IntegerLattice2.Identity, IntegerLattice2.Combine(value, IntegerLattice2.Invert(value)));
        Assert.Equal(
            IntegerLattice2.Combine(value, other),
            IntegerLattice2.Combine(other, value));
    }

    private static ConvexPolytope Tetrahedron()
    {
        List<PolytopeFace> faces = [];
        int[][] edges =
        [
            [0, 1], [0, 2], [0, 3], [1, 2], [1, 3], [2, 3],
        ];
        int[][] facets =
        [
            [0, 1, 2], [0, 1, 3], [0, 2, 3], [1, 2, 3],
        ];

        for (var vertex = 0; vertex < 4; vertex++)
        {
            faces.Add(new PolytopeFace(1 << vertex, 0));
        }

        foreach (var edge in edges)
        {
            faces.Add(new PolytopeFace((1 << edge[0]) | (1 << edge[1]), 1));
        }

        foreach (var facet in facets)
        {
            faces.Add(new PolytopeFace((1 << facet[0]) | (1 << facet[1]) | (1 << facet[2]), 2));
        }

        return new ConvexPolytope(faces);
    }
}
