using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// The bridges search's per-vertex state as one resource (C2): the discovery index and the low-link, the
// caller's property maps, as the workspace overload takes them, kept apart from the execution frames.
/// <summary>The discovery index and low-link of a low-link search, in caller-supplied storage.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TIndex">The discovery index map.</typeparam>
/// <typeparam name="TLow">The low-link map.</typeparam>
/// <param name="DiscoveryIndex">A map with no value set, filled with each vertex's discovery index.</param>
/// <param name="LowLink">A map with no value set, filled with each vertex's low-link.</param>
public readonly record struct LowLinkMaps<TVertex, TIndex, TLow>(TIndex DiscoveryIndex, TLow LowLink)
    where TVertex : notnull
    where TIndex : struct, IVertexMap<TVertex, int>
    where TLow : struct, IVertexMap<TVertex, int>;
