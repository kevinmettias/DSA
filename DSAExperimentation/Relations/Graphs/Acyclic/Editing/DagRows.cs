namespace DSAExperimentation.Relations.Graphs.Acyclic.Editing;

/// <summary>An editable graph as its edges are now, from each vertex to its children.</summary>
/// <param name="graph">The graph.</param>
public readonly struct DagRows(EditableDag graph) : IDagSuccessors<int, ListChildren<int>>
{
    /// <inheritdoc/>
    public ListChildren<int> Successors(int vertex) => graph.ChildrenOf(vertex);
}
