using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// DistanceMapReduceAlgebra with its storage taken as a property map: Enter writes each node's depth
// into TDistances, an IVertexMap, so a breadth-first reduce over a dense universe can keep its distances
// in a DenseVertexMap - one array slot per vertex, no hash - beside the dense visited set the universe
// overloads already use. The map is the walk's seed, supplied by the caller and filled in place; Seed is
// the contract's required default and holds no storage, so every entry point using this algebra seeds
// the walk explicitly.
/// <summary>A reduce algebra that records each entered node's depth in a vertex map.</summary>
/// <typeparam name="TNode">The vertex type.</typeparam>
/// <typeparam name="TDistances">The vertex map the depths are written into.</typeparam>
public readonly struct VertexMapDistanceAlgebra<TNode, TDistances> : IReduceAlgebra<TNode, TDistances>
    where TNode : notnull
    where TDistances : struct, IVertexMap<TNode, int>
{
    /// <summary>A map with no storage; the walk is always seeded with the caller's map instead.</summary>
    public static TDistances Seed => default;

    /// <summary>Records the node's depth in the map.</summary>
    /// <param name="state">The map being filled.</param>
    /// <param name="node">The node entered.</param>
    /// <param name="depth">Its edge count from the nearest root.</param>
    /// <returns>The same map.</returns>
    public static TDistances Enter(TDistances state, TNode node, int depth)
    {
        state.Set(node, depth);
        return state;
    }
}
