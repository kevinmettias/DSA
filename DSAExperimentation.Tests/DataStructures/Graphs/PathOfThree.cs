using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.Tests.DataStructures.Graphs;

// The three-vertex path 0 - 1 - 2, each edge given both ways, read as plain successors: the predecessor arms' unit
// fixture.
/// <summary>The path 0 - 1 - 2, given both ways.</summary>
public static class PathOfThree
{
    private const int Vertices = 3;

    private static readonly (int From, int To, int Weight)[] Edges = [(0, 1, 1), (1, 0, 1), (1, 2, 1), (2, 1, 1)];

    /// <summary>The number of vertices.</summary>
    public static int VertexCount => Vertices;

    /// <summary>The path's successors.</summary>
    /// <returns>The successor relation.</returns>
    public static WeightedSuccessorsAsSuccessors<int, CompressedWeightedSuccessors<int>, CompressedWeightedEdges<int>, int> Successors() =>
        new(new CompressedWeightedSuccessors<int>(new CompressedWeightedGraph<int>(VertexCount, [.. Edges])));
}
