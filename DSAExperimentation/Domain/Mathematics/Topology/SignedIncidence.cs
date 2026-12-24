namespace DSAExperimentation.Domain.Mathematics.Topology;

// The boundary operator of a directed hypergraph: an edge leaves the vertices of its tail and enters those of its head,
// and its boundary is head minus tail. A vertex may repeat, as a species does in 2A -> B, and each repeat counts. A
// vertex in both the tail and the head cancels, so the matrix does not tell an edge that uses and restores a vertex from
// one that never touches it. With one tail and one head per edge it is a directed graph's incidence matrix.
/// <summary>The signed vertex-by-edge incidence matrix of a directed hypergraph.</summary>
public static class SignedIncidence
{
    /// <summary>Builds the matrix whose column for an edge counts its head less its tail at every vertex.</summary>
    /// <param name="vertexCount">How many vertices there are, each named by its index.</param>
    /// <param name="edges">Each edge's tail and head, a vertex listed once per occurrence.</param>
    /// <returns>The vertex-by-edge matrix.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="vertexCount"/> is not positive, or an edge names a vertex past it.
    /// </exception>
    public static int[,] Of(int vertexCount, IReadOnlyList<(int[] Tail, int[] Head)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        var incidence = new int[vertexCount, edges.Count];

        for (var edge = 0; edge < edges.Count; edge++)
        {
            Count(incidence, edge, edges[edge].Tail, -1);
            Count(incidence, edge, edges[edge].Head, 1);
        }

        return incidence;
    }

    private static void Count(int[,] incidence, int edge, int[] vertices, int sign)
    {
        foreach (var vertex in vertices)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)vertex, (uint)incidence.GetLength(0), nameof(vertices));
            incidence[vertex, edge] += sign;
        }
    }
}
