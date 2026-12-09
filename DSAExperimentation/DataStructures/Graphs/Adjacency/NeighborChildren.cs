namespace DSAExperimentation.DataStructures.Graphs.Adjacency;

// An adjacency node's neighbors read as their Ids (program S; the node graph's children view): each child a pointer
// to its node and a read of its Id.
/// <summary>A node's neighbors read as their Ids.</summary>
/// <param name="neighbors">The node's neighbor list.</param>
public readonly struct NeighborChildren(List<AdjacencyNode> neighbors) : IChildren<int>
{
    /// <inheritdoc/>
    public int Count => neighbors.Count;

    /// <inheritdoc/>
    public int Get(int index) => neighbors[index].Id;
}
