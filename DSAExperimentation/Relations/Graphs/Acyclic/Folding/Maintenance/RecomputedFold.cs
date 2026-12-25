using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

/// <summary>Keeps nothing and folds the graph again each time, which is what every other way is checked against.</summary>
/// <typeparam name="TResult">The result of a vertex.</typeparam>
/// <typeparam name="TAlgebra">What a vertex makes of the results of its children.</typeparam>
/// <param name="graph">The graph.</param>
/// <param name="algebra">The algebra.</param>
public sealed class RecomputedFold<TResult, TAlgebra>(EditableDag graph, TAlgebra algebra) : IMaintainedFold<TResult>
    where TAlgebra : struct, IFoldAlgebra<int, TResult>
{
    /// <inheritdoc/>
    public TResult ResultAt(int vertex) =>
        DagFold.Fold<DagRows, int, ListChildren<int>, TAlgebra, TResult>(graph.Rows, vertex, algebra);

    /// <summary>Does nothing, because the next result is computed from what is there then.</summary>
    /// <param name="vertex">The vertex.</param>
    public void Refresh(int vertex)
    {
    }
}
