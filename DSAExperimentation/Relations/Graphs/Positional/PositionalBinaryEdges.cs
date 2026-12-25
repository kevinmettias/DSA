using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Relations.Graphs.Positional;

// The arity check both positional configurations of the right-to-left binary tree make before their shape check
// (program S): a positional graph's edges as parent-child pairs, refused unless every one sits at position 0 or 1.
// The graph-derived and the DAG-derived arm bind the arity identically, so they share it.
internal static class PositionalBinaryEdges
{
    private const string NotBinaryMessage = "A binary tree's vertices hold children only at positions 0 and 1.";

    // Every edge as a parent and its child, or a refusal naming the caller's parameter.
    internal static IReadOnlyList<(int Parent, int Child)> Of(PositionalGraph graph, string parameterName)
    {
        var edges = new List<(int Parent, int Child)>();

        for (var vertex = 0; vertex < graph.VertexCount; vertex++)
        {
            for (var index = 0; index < graph.OutDegreeOf(vertex); index++)
            {
                if (graph.PositionOf(vertex, index) is not (BinaryChildSlot.Left or BinaryChildSlot.Right))
                {
                    throw new ArgumentException(NotBinaryMessage, parameterName);
                }

                edges.Add((vertex, graph.TargetOf(vertex, index)));
            }
        }

        return edges;
    }
}
