using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using FunctionalGraphNode = DSAExperimentation.DataStructures.Graphs.Adjacency.AdjacencyNode;

namespace DSAExperimentation.LeetCode.Solutions.CountVisitedNodesInADirectedGraph;

// The graph's nodes as the dense universe the reverse view indexes by: FunctionalGraph.Build makes
// a node per id in id order, so a node's Id is its own index and VertexAt and IndexOf are inverse
// over 0 to Count - 1.
internal readonly struct FunctionalVertices(List<FunctionalGraphNode> nodes) : IDenseVertices<FunctionalGraphNode>
{
    public int Count => nodes.Count;

    public FunctionalGraphNode VertexAt(int index) => nodes[index];

    public int IndexOf(FunctionalGraphNode vertex) => vertex.Id;
}
