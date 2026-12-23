namespace DSAExperimentation.Domain.Mathematics.Topology;

/// <summary>A triangle given by three point indices in counter-clockwise orientation.</summary>
/// <param name="A">First vertex index.</param>
/// <param name="B">Second vertex index.</param>
/// <param name="C">Third vertex index.</param>
public sealed record Triangle(int A, int B, int C)
{
    /// <summary>Returns the three vertex indices in canonical sorted order.</summary>
    /// <returns>The sorted vertex indices.</returns>
    public int[] SortedVertices() => [.. new[] { A, B, C }.Order()];
}
