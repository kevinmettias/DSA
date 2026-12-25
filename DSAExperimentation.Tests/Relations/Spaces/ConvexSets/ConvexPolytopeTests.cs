using DSAExperimentation.Relations.Spaces.ConvexSets;

namespace DSAExperimentation.Tests.Relations.Spaces.ConvexSets;

// The tetrahedron face lattice has Euler characteristic 2 and its inclusion order is a partial order.
public sealed class ConvexPolytopeTests
{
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
