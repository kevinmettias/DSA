using DSAExperimentation.Relations.Orders;

namespace DSAExperimentation.Relations.Spaces.ConvexSets;

// A face of a finite convex polytope, represented by the bitmask of its vertices and its dimension.
/// <summary>A polytope face identified by its vertex mask and dimension.</summary>
/// <param name="VertexMask">The bit mask of vertices contained in the face.</param>
/// <param name="Dimension">The face dimension (0 vertex, 1 edge, 2 facet, etc.).</param>
public sealed record PolytopeFace(int VertexMask, int Dimension);

/// <summary>The U8 partial order of face inclusion on a polytope's face lattice.</summary>
public readonly struct FaceInclusionOrder : IPartialOrder<PolytopeFace>
{
    /// <inheritdoc/>
    public static bool LessThanOrEqual(PolytopeFace left, PolytopeFace right) =>
        (left.VertexMask & right.VertexMask) == left.VertexMask;
}

/// <summary>A finite convex polytope's face lattice with its Euler characteristic.</summary>
public sealed class ConvexPolytope
{
    private readonly IReadOnlyList<PolytopeFace> _faces;

    /// <summary>Builds a polytope from its finite list of faces.</summary>
    /// <param name="faces">The faces.</param>
    public ConvexPolytope(IReadOnlyList<PolytopeFace> faces)
    {
        ArgumentNullException.ThrowIfNull(faces);
        _faces = faces;
    }

    /// <summary>All faces.</summary>
    public IReadOnlyList<PolytopeFace> Faces => _faces;

    /// <summary>The Euler characteristic alternating sum of face counts by dimension.</summary>
    /// <returns>The alternating sum Σ (-1)^dim count(dim).</returns>
    public int EulerCharacteristic()
    {
        var sum = 0;

        foreach (var face in _faces)
        {
            sum += face.Dimension % 2 == 0 ? 1 : -1;
        }

        return sum;
    }
}
