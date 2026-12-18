namespace DSAExperimentation.DataStructures.Graphs;

// A universe's indices are its enumeration: one vertex per index below Count, in its order. One helper
// so every engine that enumerates a universe walks it the same way instead of keeping a copy of the loop.
internal static class VertexEnumeration
{
    internal static IEnumerable<TVertex> Of<TVertex, TVertices>(TVertices vertices)
        where TVertex : notnull
        where TVertices : struct, IVertices<TVertex>
    {
        for (var index = 0; index < vertices.Count; index++)
        {
            yield return vertices.VertexAt(index);
        }
    }
}
