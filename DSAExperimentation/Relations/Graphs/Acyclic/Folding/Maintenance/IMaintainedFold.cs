namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// What a fold means is said by its algebra and by DagFold. How its results are kept while the graph changes is a separate
// choice, and none of the answers may depend on it.
//
// Law: ResultAt(vertex) is what folding the graph afresh from that vertex gives, at any time.
/// <summary>The results of a fold over a graph that changes.</summary>
/// <typeparam name="TResult">The result of a vertex.</typeparam>
public interface IMaintainedFold<out TResult>
{
    /// <summary>Returns the result of a vertex, as the graph is now.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>The result.</returns>
    TResult ResultAt(int vertex);

    /// <summary>Says that something a vertex reads besides its children has changed, such as a value of its own.</summary>
    /// <param name="vertex">The vertex. A change of its children is noticed without being told.</param>
    void Refresh(int vertex);
}
