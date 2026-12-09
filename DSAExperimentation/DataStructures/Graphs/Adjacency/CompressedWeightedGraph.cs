namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// A weighted graph over dense integer vertices held compressed (program S; the contiguous arm of
// IWeightedSuccessors): every out-edge in two parallel arrays, targets and weights, a vertex's edges one run of
// them located by an offsets array, sorted by source so a run is contiguous. Built once from an edge list and
// read-only after, it has no list per vertex and reaches an edge by two array reads.
/// <summary>A weighted graph whose out-edges are compressed into runs of two parallel arrays.</summary>
/// <typeparam name="TWeight">The weight each edge carries.</typeparam>
public sealed class CompressedWeightedGraph<TWeight>
{
    private const string EdgeOutOfRangeMessage = "Every edge must join two vertices of the graph.";

    private readonly int[] _offsets;
    private readonly int[] _targets;
    private readonly TWeight[] _weights;

    /// <summary>The number of vertices.</summary>
    public int VertexCount { get; }

    /// <summary>Compresses the graph's edges, each from one vertex to another with a weight.</summary>
    /// <param name="vertexCount">The number of vertices, 0 to vertexCount - 1.</param>
    /// <param name="edges">The edges; their order does not matter, and within a vertex it is kept.</param>
    /// <exception cref="ArgumentException">An edge leaves the graph.</exception>
    public CompressedWeightedGraph(int vertexCount, IReadOnlyList<(int From, int To, TWeight Weight)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        VertexCount = vertexCount;
        (_offsets, _targets, _weights) = Compressed(vertexCount, edges);
    }

    /// <summary>The number of out-edges a vertex has.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its out-degree.</returns>
    public int OutDegreeOf(int vertex) => _offsets[vertex + 1] - _offsets[vertex];

    /// <summary>A vertex's index-th out-edge, its weight and target.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="index">The edge's rank among the vertex's out-edges, from 0.</param>
    /// <returns>The edge's weight and target.</returns>
    public (TWeight Weight, int Target) EdgeOf(int vertex, int index)
    {
        var at = _offsets[vertex] + index;

        return (_weights[at], _targets[at]);
    }

    // The edges grouped by source, stably, and laid out as runs: the offsets, the targets and the weights.
    private static (int[] Offsets, int[] Targets, TWeight[] Weights) Compressed(int vertexCount, IReadOnlyList<(int From, int To, TWeight Weight)> edges)
    {
        foreach (var (from, to, _) in edges)
        {
            if ((uint)from >= (uint)vertexCount || (uint)to >= (uint)vertexCount)
            {
                throw new ArgumentException(EdgeOutOfRangeMessage, nameof(edges));
            }
        }

        var sorted = edges.OrderBy(edge => edge.From).ToArray();
        var offsets = new int[vertexCount + 1];

        foreach (var edge in sorted)
        {
            offsets[edge.From + 1]++;
        }

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            offsets[vertex + 1] += offsets[vertex];
        }

        return (offsets, [.. sorted.Select(edge => edge.To)], [.. sorted.Select(edge => edge.Weight)]);
    }
}
