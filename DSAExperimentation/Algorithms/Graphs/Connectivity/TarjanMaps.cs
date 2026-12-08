using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// Tarjan's per-vertex state as one resource (C2): the discovery index, the low-link and the on-stack
// mark, each a caller's property map or set, as the workspace overload takes them. They are grouped
// because they are one kind of resource - state kept per vertex, reusable across runs on one universe -
// and kept apart from the two stacks, which are different resources with their own capacities.
/// <summary>Tarjan's per-vertex state: discovery index, low-link and the on-stack mark, in caller-supplied storage.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TIndex">The discovery index map.</typeparam>
/// <typeparam name="TLow">The low-link map.</typeparam>
/// <typeparam name="TOnStack">The set of vertices on the component stack.</typeparam>
/// <param name="DiscoveryIndex">A map with no value set, filled with each vertex's discovery index.</param>
/// <param name="LowLink">A map with no value set, filled with each vertex's low-link.</param>
/// <param name="OnStack">An empty set, filled and emptied again as components are drained.</param>
public readonly record struct TarjanMaps<TVertex, TIndex, TLow, TOnStack>(TIndex DiscoveryIndex, TLow LowLink, TOnStack OnStack)
    where TVertex : notnull
    where TIndex : struct, IVertexMap<TVertex, int>
    where TLow : struct, IVertexMap<TVertex, int>
    where TOnStack : struct, IVertexSet<TVertex>;
