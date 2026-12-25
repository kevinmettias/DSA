namespace DSAExperimentation.DataStructures.Graphs.Positional;

// A positional graph's edges as parent-child pairs, with every position dropped: what a shape check reads, which
// asks who reaches whom and not at which place. PositionalBinaryEdges reads the same edges and refuses a
// position other than 0 or 1 as it goes: the configurations that bind both conditions at once keep their one
// pass, because program S measures what their construction costs. The chain from a graph to a binary tree
// (Program Y, proof A) adds single parentage before it names positions at all, and reads the pairs through this.
internal static class PositionalEdges
{
    // Every edge as a parent and its child, in the graph's own order, vertex by vertex.
    internal static IReadOnlyList<(int Parent, int Child)> Of(PositionalGraph graph)
    {
        var edges = new List<(int Parent, int Child)>();

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            for (var index = 0; index < graph.OutDegreeOf(vertex); index++)
            {
                edges.Add((vertex, graph.TargetOf(vertex, index)));
            }
        }

        return edges;
    }
}
