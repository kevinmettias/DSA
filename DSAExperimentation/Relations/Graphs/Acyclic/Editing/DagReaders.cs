namespace DSAExperimentation.Relations.Graphs.Acyclic.Editing;

/// <summary>An editable graph turned round, from each vertex to its parents. It has no cycle either.</summary>
/// <param name="graph">The graph.</param>
public readonly struct DagReaders(EditableDag graph) : IDagSuccessors<int, ParentSlots>
{
    /// <inheritdoc/>
    public ParentSlots Successors(int vertex) => graph.ParentsOf(vertex);
}
