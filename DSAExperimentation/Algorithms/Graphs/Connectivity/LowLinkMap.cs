using DSAExperimentation.DataStructures.Graphs.Properties;

namespace DSAExperimentation.Algorithms.Graphs.Connectivity;

// A vertex's discovery index or low-link, which the low-link searches set before they read one. One
// helper so Tarjan's strongly connected components, the bridges and articulation points search and
// their bounded forms read the same map the same way.
internal static class LowLinkMap
{
    internal static int Read<TVertex, TMap>(TMap map, TVertex vertex)
        where TVertex : notnull
        where TMap : struct, IVertexMap<TVertex, int>
    {
        _ = map.TryGetValue(vertex, out var value);
        return value;
    }
}
