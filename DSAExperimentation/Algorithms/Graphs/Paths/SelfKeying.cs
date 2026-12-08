namespace DSAExperimentation.Algorithms.Graphs.Paths;

// The keying in which a vertex is its own key: no universe, no translation.
internal readonly struct SelfKeying<TVertex> : IFrontierKeying<TVertex, TVertex>
    where TVertex : notnull
{
    public TVertex KeyOf(TVertex vertex) => vertex;

    public TVertex VertexOf(TVertex key) => key;
}
