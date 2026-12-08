namespace DSAExperimentation.DataStructures.Graphs.Positional;

// A general directed graph whose edges carry a position (program S; the fully configurable arm of the
// right-to-left binary tree experiment): any vertex may have any number of out-edges, each labelled with its
// position among the vertex's children, and nothing about topology is assumed - a vertex may be reached
// twice, and cycles are allowed. Stored compressed: a vertex's edges are one run of two parallel arrays,
// sorted by position, the run located by an offsets array. Topology, arity and order are each decided by
// whoever reads it: PositionalGraphSuccessors injects the order, and a configuration such as
// PositionalGraphAsRightToLeftBinaryTree checks and declares the topology and the arity it binds.
/// <summary>A directed graph whose out-edges are labelled with their positions among a vertex's children.</summary>
public sealed class PositionalGraph
{
    private const string EdgeOutOfRangeMessage = "Every edge must join two vertices of the graph.";
    private const string NegativePositionMessage = "A position is a child's place among its siblings, at least 0.";
    private const string DuplicatePositionMessage = "A vertex holds at most one child at each position.";

    private readonly int[] _offsets;
    private readonly int[] _targets;
    private readonly int[] _positions;

    /// <summary>The number of vertices.</summary>
    public int VertexCount { get; }

    /// <summary>Creates the graph from its edges, each from a vertex to a child at a position.</summary>
    /// <param name="vertexCount">The number of vertices, 0 to vertexCount - 1.</param>
    /// <param name="edges">The edges; their order does not matter.</param>
    /// <exception cref="ArgumentException">An edge leaves the graph, has a negative position, or repeats a vertex's position.</exception>
    public PositionalGraph(int vertexCount, IReadOnlyList<(int From, int To, int Position)> edges)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(vertexCount);
        ArgumentNullException.ThrowIfNull(edges);
        VertexCount = vertexCount;
        (_offsets, _targets, _positions) = Compressed(vertexCount, edges);
    }

    /// <summary>The number of out-edges a vertex has.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its out-degree.</returns>
    public int OutDegreeOf(int vertex) => _offsets[vertex + 1] - _offsets[vertex];

    /// <summary>The target of a vertex's index-th out-edge, in position order.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="index">The edge's rank among the vertex's out-edges, from 0.</param>
    /// <returns>The edge's target.</returns>
    public int TargetOf(int vertex, int index) => _targets[_offsets[vertex] + index];

    /// <summary>The position of a vertex's index-th out-edge, in position order.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <param name="index">The edge's rank among the vertex's out-edges, from 0.</param>
    /// <returns>The edge's position.</returns>
    public int PositionOf(int vertex, int index) => _positions[_offsets[vertex] + index];

    // The edges sorted by vertex and position, checked, and laid out as runs: the offsets, the targets and the
    // positions.
    private static (int[] Offsets, int[] Targets, int[] Positions) Compressed(int vertexCount, IReadOnlyList<(int From, int To, int Position)> edges)
    {
        var sorted = edges.OrderBy(edge => edge.From).ThenBy(edge => edge.Position).ToArray();
        Validate(vertexCount, sorted, nameof(edges));

        return (OffsetsOf(vertexCount, sorted), [.. sorted.Select(edge => edge.To)], [.. sorted.Select(edge => edge.Position)]);
    }

    // Refuses an edge leaving the graph, a negative position or a repeated one, naming the caller's parameter.
    private static void Validate(int vertexCount, (int From, int To, int Position)[] sorted, string parameterName)
    {
        for (var index = 0; index < sorted.Length; index++)
        {
            var (from, to, position) = sorted[index];

            if ((uint)from >= (uint)vertexCount || (uint)to >= (uint)vertexCount)
            {
                throw new ArgumentException(EdgeOutOfRangeMessage, parameterName);
            }

            if (position < 0)
            {
                throw new ArgumentException(NegativePositionMessage, parameterName);
            }

            var repeatsThePosition = index > 0 && sorted[index - 1].From == from && sorted[index - 1].Position == position;

            if (repeatsThePosition)
            {
                throw new ArgumentException(DuplicatePositionMessage, parameterName);
            }
        }
    }

    private static int[] OffsetsOf(int vertexCount, (int From, int To, int Position)[] sorted)
    {
        var offsets = new int[vertexCount + 1];

        foreach (var edge in sorted)
        {
            offsets[edge.From + 1]++;
        }

        for (var vertex = 0; vertex < vertexCount; vertex++)
        {
            offsets[vertex + 1] += offsets[vertex];
        }

        return offsets;
    }
}
