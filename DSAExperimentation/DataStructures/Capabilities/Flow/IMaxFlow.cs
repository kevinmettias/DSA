using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;

namespace DSAExperimentation.DataStructures.Capabilities.Flow;

/// <summary>The result of a maximum-flow computation: value, residual graph and positive flows.</summary>
/// <param name="MaximumFlow">The maximum flow value.</param>
/// <param name="Residual">The positive residual-capacity arcs.</param>
/// <param name="Flows">The flow on directed vertex pairs.</param>
public sealed record FlowResult(
    long MaximumFlow,
    WeightedAdjacencyArray<long> Residual,
    IReadOnlyDictionary<(int From, int To), long> Flows)
{
    /// <summary>The flow on a directed vertex pair, zero when absent.</summary>
    /// <param name="from">The source vertex.</param>
    /// <param name="to">The target vertex.</param>
    /// <returns>The flow value.</returns>
    public long FlowOn(int from, int to) =>
        Flows.TryGetValue((from, to), out var flow) ? flow : 0L;
}

/// <summary>A maximum-flow strategy over a weighted adjacency network.</summary>
public interface IMaxFlow
{
    /// <summary>Computes a maximum flow from source to sink.</summary>
    /// <param name="network">The directed capacity network as weighted successors.</param>
    /// <param name="vertexCount">The number of vertices.</param>
    /// <param name="source">The source vertex.</param>
    /// <param name="sink">The sink vertex, not the source.</param>
    /// <returns>The flow value, residual graph and edge flows.</returns>
    FlowResult Compute(
        IWeightedSuccessors<int, ListEdges<int, long>, long> network,
        int vertexCount,
        int source,
        int sink);
}
