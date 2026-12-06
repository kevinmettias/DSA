
// One node of LC 2493's undirected graph, with Neighbors holding every node it shares an edge
// with.
using GroupNode = DSAExperimentation.DataStructures.Graphs.Adjacency.AdjacencyNode;

namespace DSAExperimentation.LeetCode.Solutions.DivideNodesIntoTheMaximumNumberOfGroups;

// LC 2493's (n, edges) input materialized as GroupNode objects. The edges are
// undirected, so every listed pair is wired in both directions - which is
// exactly the symmetric-adjacency precondition
// Algorithms.Graphs.Bipartiteness.BipartiteCheck documents.
//
// This exists as a type rather than a bare node list so a benchmark can hoist
// construction into [GlobalSetup] and hand the prepared graph to the strategy's
// second overload without that overload becoming ambiguous with the
// LeetCode-shaped one (ARCHITECTURE.md #17.4).
internal sealed class GroupGraph
{
    // Every node, including any that no edge touches: the answer sums each
    // connected component's own best grouping, and an isolated node is a
    // component contributing one group.
    public IReadOnlyList<GroupNode> Nodes { get; }

    private GroupGraph(IReadOnlyList<GroupNode> nodes) => Nodes = nodes;

    public static GroupGraph Build(int nodeCount, int[][] edges)
    {
        // Slot i holds node i, so LeetCode's 1..n numbering indexes directly;
        // slot 0 is an unused placeholder that carries no edges and is dropped
        // before the graph is returned.
        var byId = LeetCodeAdjacency.OneBased<GroupNode>(
            nodeCount, edges, id => new GroupNode(id), (node, _, farNode, _) => node.Neighbors.Add(farNode));

        return new GroupGraph(byId[DivideNodesIntoTheMaximumNumberOfGroupsSolution.FirstNode..]);
    }
}
