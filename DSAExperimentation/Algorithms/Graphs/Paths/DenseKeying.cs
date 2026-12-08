using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Algorithms.Graphs.Paths;

// A dense universe's keying: a vertex's key is its index, and an index's vertex is the universe's.
internal readonly struct DenseKeying<TVertex, TVertices>(TVertices vertices) : IFrontierKeying<TVertex, int>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    public int KeyOf(TVertex vertex) => vertices.IndexOf(vertex);

    public TVertex VertexOf(int key) => vertices.VertexAt(key);
}
