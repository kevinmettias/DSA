using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using RequiredPathsNode = DSAExperimentation.DataStructures.Graphs.Adjacency.WeightedAdjacencyNode<long>;

namespace DSAExperimentation.LeetCode.Solutions.MinimumWeightedSubgraphWithTheRequiredPaths;

// The forward orientation's nodes as the dense universe the reverse view indexes by: node i is
// vertex i, so a node's own Id is its index and VertexAt and IndexOf are inverse over 0 to Count - 1.
internal readonly struct ForwardVertices(RequiredPathsNode[] nodes) : IDenseVertices<RequiredPathsNode>
{
    public int Count => nodes.Length;

    public RequiredPathsNode VertexAt(int index) => nodes[index];

    public int IndexOf(RequiredPathsNode vertex) => vertex.Id;
}
