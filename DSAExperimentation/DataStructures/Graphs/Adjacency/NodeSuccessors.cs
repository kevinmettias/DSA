using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// The object graph as dense successors (program S; the pointer arm of the unweighted representations): each vertex an
// AdjacencyNode holding a list of neighbor nodes, read through the vertex's node and each neighbor's own Id - a pointer
// chase per child, where the arrays read a slice of ints in place.
/// <summary>Successors read off a graph of adjacency nodes, each vertex its node's Id.</summary>
/// <param name="nodes">The nodes, each at the position of its own Id.</param>
public readonly struct NodeSuccessors(AdjacencyNode[] nodes) : ISuccessors<int, NeighborChildren>
{
    /// <inheritdoc/>
    public NeighborChildren Successors(int vertex) => new(nodes[vertex].Neighbors);

    /// <summary>Builds the node graph of a vertex count and a directed edge list.</summary>
    /// <param name="vertexCount">The number of vertices, numbered from zero.</param>
    /// <param name="edges">Each edge's source and target.</param>
    /// <returns>The successors over one node per vertex.</returns>
    public static NodeSuccessors Of(int vertexCount, IReadOnlyList<(int From, int To)> edges)
    {
        ArgumentNullException.ThrowIfNull(edges);
        AdjacencyNode[] nodes = [.. Enumerable.Range(0, vertexCount).Select(id => new AdjacencyNode(id))];

        foreach (var (from, to) in edges)
        {
            nodes[from].Neighbors.Add(nodes[to]);
        }

        return new NodeSuccessors(nodes);
    }
}
