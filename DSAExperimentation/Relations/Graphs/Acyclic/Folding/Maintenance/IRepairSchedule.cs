using DSAExperimentation.Relations.Graphs.Acyclic.Editing;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

// Law: when Settle returns, neither the asked vertex nor anything below it is stale. A vertex is settled only while it is
// stale and nothing below it is, so at most once.
/// <summary>Which vertices are repaired when a result is asked for, and in what order.</summary>
public interface IRepairSchedule
{
    /// <summary>Hears that a vertex has to be repaired before its result can be used.</summary>
    /// <param name="graph">The graph.</param>
    /// <param name="vertex">The vertex.</param>
    void Stale(EditableDag graph, int vertex);

    /// <summary>Sees to it that the result of a vertex can be used.</summary>
    /// <typeparam name="TSettler">What repairs one vertex.</typeparam>
    /// <param name="graph">The graph.</param>
    /// <param name="asked">The vertex.</param>
    /// <param name="settler">Repairs one vertex and calls <see cref="Stale"/> for its parents if it came out different.</param>
    void Settle<TSettler>(EditableDag graph, int asked, TSettler settler)
        where TSettler : IVertexSettler;
}
