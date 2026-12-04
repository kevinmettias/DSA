using DSAExperimentation.DataStructures.Graph.Contracts.Topologies;

namespace DSAExperimentation.Algorithms.Walking;

// The graph-safe guard a dense universe earns: an index is the vertex's own identity, so "have I
// visited this vertex" is one bool slot, and a walk pays no hash and no set entry. The array is
// sized by the universe's count once, in the constructor; ShouldVisit reads and sets the vertex's
// own slot. Copies alias the one array by design, as TrackedVisitGuard's copies alias its set, so
// threading the guard by value still shares what it remembers.
//
// Internal for the same reason as TrackedVisitGuard: a validly constructed guard is only useful
// paired with the internal engine, so construction stays out of outside hands. Only Reduce's
// universe overloads construct one, and they are the only way a caller reaches it.
internal readonly struct DenseVisitGuard<TVertex, TVertices> : IVisitGuard<TVertex>
    where TVertex : notnull
    where TVertices : struct, IDenseVertices<TVertex>
{
    private readonly TVertices _vertices;

    private readonly bool[] _visited;

    internal DenseVisitGuard(TVertices vertices)
    {
        _vertices = vertices;
        _visited = new bool[vertices.Count];
    }

    public bool ShouldVisit(TVertex vertex)
    {
        var index = _vertices.IndexOf(vertex);

        if (_visited[index])
        {
            return false;
        }

        _visited[index] = true;
        return true;
    }
}
