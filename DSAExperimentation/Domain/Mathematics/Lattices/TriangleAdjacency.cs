namespace DSAExperimentation.Domain.Mathematics.Lattices;

// Which triangles of the triangular tiling count as a triangle's neighbors: the three across its
// edges, or the twelve that share at least one of its vertices, the edge neighbors among them.
/// <summary>A triangle's neighbors in the triangular tiling: across an edge, or at a vertex.</summary>
public enum TriangleAdjacency
{
    /// <summary>The three triangles across its edges.</summary>
    Edge = 0,

    /// <summary>The twelve triangles that share a vertex with it, the three across its edges among them.</summary>
    Vertex = 1,
}
