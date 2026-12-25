namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

/// <summary>The results kept for a run of vertices, in the order of the run.</summary>
/// <typeparam name="TResult">The result of a vertex.</typeparam>
/// <param name="vertices">The vertices.</param>
/// <param name="results">The results kept, by vertex.</param>
public readonly struct RowResults<TResult>(IReadOnlyList<int> vertices, List<TResult> results) : IChildren<TResult>
{
    /// <inheritdoc/>
    public int Count => vertices.Count;

    /// <inheritdoc/>
    public TResult Get(int index) => results[vertices[index]];
}
